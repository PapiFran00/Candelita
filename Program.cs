using CalendarioCande.Data;
using CalendarioCande.Services;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configuración de puerto para Render / Docker (variable PORT o 10000 por defecto)
var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

// Configuración de base de datos SQLite
builder.Services.AddDbContext<CalendarioDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("CalendarioDb") ?? "Data Source=calendario.db"));

// Configuración de CalendarioSettings y Servicios
builder.Services.Configure<CalendarioSettings>(builder.Configuration.GetSection("CalendarioSettings"));
builder.Services.AddHttpClient<IDateTimeProvider, TimeService>();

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
