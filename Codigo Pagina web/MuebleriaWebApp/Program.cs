
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Data;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Servicios MVC con vistas
builder.Services.AddControllersWithViews();

// Servicio que controla el proveedor de base de datos
builder.Services.AddSingleton<DatabaseProviderService>();

// Configuración dinámica de SQL Server y PostgreSQL
builder.Services.AddDbContext<TiendaMueblesContext>((serviceProvider, options) =>
{
    var databaseProvider = serviceProvider.GetRequiredService<DatabaseProviderService>();

    if (databaseProvider.CurrentProvider == "SqlServer")
    {
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection")
        );
    }
    else if (databaseProvider.CurrentProvider == "PostgreSQL")
    {
        options.UseNpgsql(
            builder.Configuration.GetConnectionString("PostgreSQLConnection")
        );
    }
    else
    {
        throw new InvalidOperationException(
            "El proveedor de base de datos seleccionado no es válido."
        );
    }
});

// Servicio para las contraseñas de clientes
builder.Services.AddScoped<IPasswordHasher<CuentaCliente>, PasswordHasher<CuentaCliente>>();

// Configuración de autenticación mediante cookies
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Cuenta/Login";
        options.AccessDeniedPath = "/Cuenta/Denegado";
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    });

var app = builder.Build();
Console.WriteLine($"ENTORNO ACTUAL: {app.Environment.EnvironmentName}");

// Configuración HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Primero autenticación, después autorización
app.UseAuthentication();
app.UseAuthorization();

// Rutas MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Cuenta}/{action=Login}/{id?}"
);

// Rutas API
app.MapControllers();

app.Run();
