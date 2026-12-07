
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Data;
using MuebleriaWebApp.Models;

namespace MuebleriaWebApp.Controllers
{
    public class CatalogoController : Controller
    {
        private readonly TiendaMueblesContext _context;

        public CatalogoController(TiendaMueblesContext context)
        {
            _context = context;
        }

        // Catálogo público
        public async Task<IActionResult> Index()
        {
            var productos = await _context.Productos
                .AsNoTracking()
                .Where(p => p.IsActive)
                .Include(p => p.ImagenesProductos
                    .Where(i => i.IsActive))
                .OrderBy(p => p.Nombre)
                .ToListAsync();

            return View(productos);
        }

        // Detalles de un producto
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var producto = await _context.Productos
                .AsNoTracking()
                .Include(p => p.Categoria)
                .Include(p => p.Marca)
                .Include(p => p.Modelo)
                .Include(p => p.Subcategoria)
                .Include(p => p.ImagenesProductos
                    .Where(i => i.IsActive))
                .FirstOrDefaultAsync(p =>
                    p.ProductoId == id && p.IsActive);

            if (producto == null)
                return NotFound();

            return View(producto);
        }
    }
}
