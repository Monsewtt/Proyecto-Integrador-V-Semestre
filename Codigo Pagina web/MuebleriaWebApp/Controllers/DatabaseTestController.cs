
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Data;

namespace MuebleriaWebApp.Controllers
{
    public class DatabaseTestController : Controller
    {
        private readonly IConfiguration _configuration;

        public DatabaseTestController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> PostgreSQL()
        {
            var options = new DbContextOptionsBuilder<TiendaMueblesContext>();

            options.UseNpgsql(
                _configuration.GetConnectionString("PostgreSQLConnection")
            );

            try
            {
                await using var context =
                    new TiendaMueblesContext(options.Options);

                var conexion = await context.Database.CanConnectAsync();

                if (!conexion)
                {
                    return Content("No se pudo conectar a PostgreSQL.");
                }

                var totalProductos = await context.Productos.CountAsync();

                return Content(
                    $"Conexión correcta a PostgreSQL. Productos encontrados: {totalProductos}"
                );
            }
            catch (Exception ex)
            {
                return Content(
                    $"Error al conectar con PostgreSQL: {ex.Message}"
                );
            }
        }
    }
}
