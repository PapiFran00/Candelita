using System.Text.Json;
using CalendarioCande.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CalendarioCande.Services;

public class CalendarioSettings
{
    public bool DesbloquearTodosLosDias { get; set; } = true;
    public bool DevMode { get; set; } = true;
    public int? DiaSimulado { get; set; } = null;
    public string TimeZoneId { get; set; } = "America/Argentina/Buenos_Aires";
    public DateTime FechaInicioRelacion { get; set; } = new(2025, 12, 6, 0, 0, 0);
    public DateTime FechaConocieron { get; set; } = new(2024, 9, 8, 0, 0, 0);
}

public class TimeService : IDateTimeProvider
{
    private readonly HttpClient _httpClient;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly CalendarioSettings _settings;
    private readonly ILogger<TimeService> _logger;

    private static readonly object _cacheLock = new();
    private static long _lastCheckTickMs = -1;
    private static DateTime _lastKnownArgTime;
    private const long CacheDurationMs = 2 * 60 * 1000; // 2 minutos (reloj monotónico inmune a cambios de hora del SO)

    public TimeService(
        HttpClient httpClient,
        IServiceScopeFactory scopeFactory,
        IOptions<CalendarioSettings> settings,
        ILogger<TimeService> logger)
    {
        _httpClient = httpClient;
        _scopeFactory = scopeFactory;
        _settings = settings.Value;
        _logger = logger;
    }

    public bool DesbloquearTodosLosDias() => _settings.DesbloquearTodosLosDias;

    public int ObtenerDiaSimulado() => _settings.DiaSimulado ?? 0;

    public async Task<DateTime> ObtenerHoraArgentinaAsync()
    {
        // En modo simulación para pruebas
        if (_settings.DiaSimulado.HasValue && _settings.DiaSimulado.Value >= 1 && _settings.DiaSimulado.Value <= 31)
        {
            return new DateTime(DateTime.UtcNow.Year, 12, _settings.DiaSimulado.Value, 12, 0, 0);
        }

        // Caché monotónica: usa Environment.TickCount64 para que cambiar el reloj del dispositivo jamás afecte la hora
        lock (_cacheLock)
        {
            if (_lastCheckTickMs >= 0)
            {
                var elapsedMs = Environment.TickCount64 - _lastCheckTickMs;
                if (elapsedMs >= 0 && elapsedMs < CacheDurationMs)
                {
                    return _lastKnownArgTime.AddMilliseconds(elapsedMs);
                }
            }
        }

        // 1. Fuente autoritativa principal: Reloj NTP del servidor PostgreSQL en Supabase (imposible de trucar desde el dispositivo)
        var dbArgTime = await TryObtenerHoraDesdeSupabaseAsync();
        if (dbArgTime.HasValue)
        {
            GuardarEnCache(dbArgTime.Value);
            return dbArgTime.Value;
        }

        // 2. Respaldo ultrarrápido (<150ms): Encabezado HTTP Date de servidores confiables (Google / Cloudflare)
        var httpDateArg = await TryObtenerHoraDesdeHttpDateAsync("https://www.google.com")
                          ?? await TryObtenerHoraDesdeHttpDateAsync("https://1.1.1.1");
        if (httpDateArg.HasValue)
        {
            GuardarEnCache(httpDateArg.Value);
            return httpDateArg.Value;
        }

        // 3. Respaldo secundario: WorldTimeAPI
        var apiArgTime = await TryObtenerHoraDesdeWorldTimeApiAsync();
        if (apiArgTime.HasValue)
        {
            GuardarEnCache(apiArgTime.Value);
            return apiArgTime.Value;
        }

        // 4. Último recurso (solo si no hay acceso a red en absoluto): reloj del servidor en UTC-3
        var fallbackArg = ConvertirUtcAArgentina(DateTime.UtcNow);
        GuardarEnCache(fallbackArg);
        return fallbackArg;
    }

    private async Task<DateTime?> TryObtenerHoraDesdeSupabaseAsync()
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<CalendarioDbContext>();
            if (!db.Database.IsNpgsql())
                return null;

            var conn = db.Database.GetDbConnection();
            var shouldClose = conn.State != System.Data.ConnectionState.Open;
            if (shouldClose)
                await conn.OpenAsync();

            try
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT timezone('America/Argentina/Buenos_Aires', now())";
                cmd.CommandTimeout = 3;
                var result = await cmd.ExecuteScalarAsync();
                if (result is DateTime dt)
                {
                    return DateTime.SpecifyKind(dt, DateTimeKind.Unspecified);
                }
            }
            finally
            {
                if (shouldClose)
                    await conn.CloseAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning("No se pudo obtener hora desde Supabase ({Message}). Probando respaldo HTTP.", ex.Message);
        }

        return null;
    }

    private async Task<DateTime?> TryObtenerHoraDesdeHttpDateAsync(string url)
    {
        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Head, url);
            using var resp = await _httpClient.SendAsync(req, HttpCompletionOption.ResponseHeadersRead);
            if (resp.Headers.Date.HasValue)
            {
                return ConvertirUtcAArgentina(resp.Headers.Date.Value.UtcDateTime);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Fallo HTTP Date en {Url}: {Message}", url, ex.Message);
        }

        return null;
    }

    private async Task<DateTime?> TryObtenerHoraDesdeWorldTimeApiAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("https://worldtimeapi.org/api/timezone/America/Argentina/Buenos_Aires");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(content);
                if (doc.RootElement.TryGetProperty("datetime", out var dtElement) &&
                    DateTimeOffset.TryParse(dtElement.GetString(), out var dto))
                {
                    return DateTime.SpecifyKind(dto.DateTime, DateTimeKind.Unspecified);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Fallo al consultar WorldTimeAPI ({Message}).", ex.Message);
        }

        return null;
    }

    private static DateTime ConvertirUtcAArgentina(DateTime utcTime)
    {
        var utc = DateTime.SpecifyKind(utcTime, DateTimeKind.Utc);
        if (TimeZoneInfo.TryFindSystemTimeZoneById("America/Argentina/Buenos_Aires", out var tzIana))
        {
            return DateTime.SpecifyKind(TimeZoneInfo.ConvertTimeFromUtc(utc, tzIana), DateTimeKind.Unspecified);
        }
        if (TimeZoneInfo.TryFindSystemTimeZoneById("Argentina Standard Time", out var tzWin))
        {
            return DateTime.SpecifyKind(TimeZoneInfo.ConvertTimeFromUtc(utc, tzWin), DateTimeKind.Unspecified);
        }
        return DateTime.SpecifyKind(utc.AddHours(-3), DateTimeKind.Unspecified);
    }

    private static void GuardarEnCache(DateTime argTime)
    {
        lock (_cacheLock)
        {
            _lastKnownArgTime = argTime;
            _lastCheckTickMs = Environment.TickCount64;
        }
    }

    public TimeSpan TiempoJuntos(DateTime fechaInicio)
    {
        var ahora = _lastKnownArgTime != default ? _lastKnownArgTime : ConvertirUtcAArgentina(DateTime.UtcNow);
        return ahora > fechaInicio ? ahora - fechaInicio : TimeSpan.Zero;
    }
}
