using CalendarioCande.Data;
using CalendarioCande.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configuración de base de datos SQLite
builder.Services.AddDbContext<CalendarioDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("CalendarioDb") ?? "Data Source=calendario.db"));

// Configuración de CalendarioSettings y Servicios
builder.Services.Configure<CalendarioSettings>(builder.Configuration.GetSection("CalendarioSettings"));
builder.Services.AddHttpClient<IDateTimeProvider, TimeService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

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
    app.UseHttpsRedirection();
}

app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

// Ruta por defecto dirigida a Calendario
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Calendario}/{action=Index}/{id?}");

app.Run();
