using System.Text.Json;
using Microsoft.Extensions.Options;

namespace CalendarioCande.Services;

public class CalendarioSettings
{
    public bool DesbloquearTodosLosDias { get; set; } = true; // Permite ver todo para pruebas del usuario
    public bool DevMode { get; set; } = true;
    public int? DiaSimulado { get; set; } = null;
    public string TimeZoneId { get; set; } = "America/Argentina/Buenos_Aires";
    public DateTime FechaInicioRelacion { get; set; } = new(2025, 12, 6, 0, 0, 0);
    public DateTime FechaConocieron { get; set; } = new(2024, 9, 8, 0, 0, 0);
}

public class TimeService : IDateTimeProvider
{
    private readonly HttpClient _httpClient;
    private readonly CalendarioSettings _settings;
    private readonly ILogger<TimeService> _logger;
    private static DateTime? _lastApiCheck;
    private static DateTime _lastKnownArgTime;

    public TimeService(HttpClient httpClient, IOptions<CalendarioSettings> settings, ILogger<TimeService> logger)
    {
        _httpClient = httpClient;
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

        // Cache corta de 5 minutos para no saturar la API externa
        if (_lastApiCheck.HasValue && (DateTime.UtcNow - _lastApiCheck.Value).TotalMinutes < 5)
        {
            var elapsed = DateTime.UtcNow - _lastApiCheck.Value;
            return _lastKnownArgTime.Add(elapsed);
        }

        try
        {
            // Intentamos consultar WorldTimeAPI para Buenos Aires
            _httpClient.Timeout = TimeSpan.FromSeconds(3);
            var response = await _httpClient.GetAsync("https://worldtimeapi.org/api/timezone/America/Argentina/Buenos_Aires");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(content);
                if (doc.RootElement.TryGetProperty("datetime", out var dtElement))
                {
                    if (DateTimeOffset.TryParse(dtElement.GetString(), out var dto))
                    {
                        _lastApiCheck = DateTime.UtcNow;
                        _lastKnownArgTime = dto.DateTime;
                        return _lastKnownArgTime;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Fallo al consultar WorldTimeAPI ({Message}). Usando fallback UTC-3.", ex.Message);
        }

        // Fallback seguro: zona horaria UTC-3 (Argentina - compatible con Linux y Windows)
        var timeUtc = DateTime.UtcNow;
        if (TimeZoneInfo.TryFindSystemTimeZoneById("America/Argentina/Buenos_Aires", out var tzIana))
        {
            _lastKnownArgTime = TimeZoneInfo.ConvertTimeFromUtc(timeUtc, tzIana);
        }
        else if (TimeZoneInfo.TryFindSystemTimeZoneById("Argentina Standard Time", out var tzWin))
        {
            _lastKnownArgTime = TimeZoneInfo.ConvertTimeFromUtc(timeUtc, tzWin);
        }
        else
        {
            _lastKnownArgTime = DateTime.SpecifyKind(timeUtc.AddHours(-3), DateTimeKind.Unspecified);
        }

        _lastApiCheck = DateTime.UtcNow;
        return _lastKnownArgTime;
    }

    public TimeSpan TiempoJuntos(DateTime fechaInicio)
    {
        var ahora = _lastKnownArgTime != default ? _lastKnownArgTime : DateTime.UtcNow.AddHours(-3);
        return ahora > fechaInicio ? ahora - fechaInicio : TimeSpan.Zero;
    }
}
