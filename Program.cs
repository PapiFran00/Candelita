using CalendarioCande.Data;
using CalendarioCande.Services;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configuración de puerto para Render / Docker (variable PORT o 10000 por defecto)
var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

// Configuración de base de datos (Soporta PostgreSQL/Supabase y SQLite con fallback)
var rawConn = builder.Configuration.GetConnectionString("CalendarioDb")
              ?? Environment.GetEnvironmentVariable("DATABASE_URL")
              ?? "Data Source=calendario.db";

if (rawConn.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) ||
    rawConn.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase) ||
    rawConn.Contains("Host=", StringComparison.OrdinalIgnoreCase) ||
    rawConn.Contains("Server=", StringComparison.OrdinalIgnoreCase))
{
    string npgsqlConn = rawConn;
    if (rawConn.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) ||
        rawConn.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
    {
        var uri = new Uri(rawConn);
        var userInfo = uri.UserInfo.Split(':');
        var csb = new Npgsql.NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = uri.AbsolutePath.TrimStart('/'),
            Username = Uri.UnescapeDataString(userInfo[0]),
            Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : "",
            SslMode = Npgsql.SslMode.Require
        };
        npgsqlConn = csb.ConnectionString;
    }

    builder.Services.AddDbContext<CalendarioDbContext>(options =>
        options.UseNpgsql(npgsqlConn));
}
else
{
    builder.Services.AddDbContext<CalendarioDbContext>(options =>
        options.UseSqlite(rawConn));
}

// Configuración de CalendarioSettings y Servicios
builder.Services.Configure<CalendarioSettings>(builder.Configuration.GetSection("CalendarioSettings"));
builder.Services.AddHttpClient<IDateTimeProvider, TimeService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(3);
});
builder.Services.AddSingleton<VoucherImageService>();

// Soporte para proxy reverso de Render (terminación SSL en el borde)
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseForwardedHeaders();

// Inicializar y sembrar base de datos si no existe
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CalendarioDbContext>();
    await CalendarioDbSeeder.SeedAsync(context);

    // Blindaje: si algún día futuro quedó abierto accidentalmente (ej. prueba local), re-bloquearlo automáticamente
    var timeService = scope.ServiceProvider.GetRequiredService<IDateTimeProvider>();
    if (!timeService.DesbloquearTodosLosDias())
    {
        var fechaArg = await timeService.ObtenerHoraArgentinaAsync();
        var diaHoy = (fechaArg.Month == 12) ? fechaArg.Day : (timeService.ObtenerDiaSimulado() > 0 ? timeService.ObtenerDiaSimulado() : 0);
        var futurosAbiertos = await context.DiasEstado
            .Where(e => e.NumeroDia > diaHoy && (e.Abierto || e.ValeCanjeado))
            .ToListAsync();

        if (futurosAbiertos.Count > 0)
        {
            foreach (var futuro in futurosAbiertos)
            {
                futuro.Abierto = false;
                futuro.FechaApertura = null;
                futuro.ValeCanjeado = false;
                futuro.FechaCanje = null;
            }
            await context.SaveChangesAsync();
        }
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    // Render maneja la terminación HTTPS externamente
}

app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

// Ruta por defecto dirigida a Calendario
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Calendario}/{action=Index}/{id?}");

app.Run();
