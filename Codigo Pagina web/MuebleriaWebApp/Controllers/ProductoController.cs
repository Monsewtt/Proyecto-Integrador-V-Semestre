
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Data;
using MuebleriaWebApp.Models;

namespace MuebleriaWebApp.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ProductosController : Controller
    {
        private readonly TiendaMueblesContext _context;

        public ProductosController(TiendaMueblesContext context)
        {
            _context = context;
        }

        // Obtener el ID del administrador que inició sesión
        private int? ObtenerUsuarioId()
        {
            return int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int id
            ) ? id : null;
        }

        // Limpiar validaciones de propiedades de navegación
        private void LimpiarValidacionNavegaciones()
        {
            string[] propiedades =
            {
                nameof(Producto.Categoria),
                nameof(Producto.Marca),
                nameof(Producto.Modelo),
                nameof(Producto.Subcategoria),
                nameof(Producto.IdUserCreateNavigation),
                nameof(Producto.IdUserDeleteNavigation),
                nameof(Producto.IdUserUpdateNavigation)
            };

            foreach (var propiedad in propiedades)
                ModelState.Remove(propiedad);
        }

        // Cargar listas desplegables
        private async Task CargarListasAsync(
            int? marcaId = null,
            int? modeloId = null)
        {
            ViewBag.Categorias = new SelectList(
                await _context.CategoriasProductos
                    .AsNoTracking()
                    .Where(c => c.IsActive)
                    .OrderBy(c => c.Nombre)
                    .ToListAsync(),
                "CategoriaId",
                "Nombre"
            );

            ViewBag.Subcategorias = new SelectList(
                await _context.SubcategoriasProductos
                    .AsNoTracking()
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.Nombre)
                    .ToListAsync(),
                "SubcategoriaId",
                "Nombre"
            );

            ViewBag.Marcas = new SelectList(
                await _context.Marcas
                    .AsNoTracking()
                    .Where(m => m.IsActive)
                    .OrderBy(m => m.Nombre)
                    .ToListAsync(),
                "MarcaId",
                "Nombre",
                marcaId
            );

            var modelos = new List<Modelo>();

            // Solo cargar modelos de la marca seleccionada
            if (marcaId.HasValue)
            {
                modelos = await _context.Modelos
                    .AsNoTracking()
                    .Where(m =>
                        m.IsActive &&
                        m.MarcaId == marcaId.Value
                    )
                    .OrderBy(m => m.Nombre)
                    .ToListAsync();
            }

            ViewBag.Modelos = new SelectList(
                modelos,
                "ModeloId",
                "Nombre",
                modeloId
            );
        }

        // Validar relaciones entre categoría, subcategoría,
        // marca y modelo
        private async Task<bool> RelacionesValidasAsync(
            Producto producto)
        {
            bool categoriaExiste =
                await _context.CategoriasProductos.AnyAsync(c =>
                    c.CategoriaId == producto.CategoriaId &&
                    c.IsActive
                );

            bool marcaExiste =
                await _context.Marcas.AnyAsync(m =>
                    m.MarcaId == producto.MarcaId &&
                    m.IsActive
                );

            if (!categoriaExiste)
            {
                ModelState.AddModelError(
                    "CategoriaId",
                    "Selecciona una categoría válida."
                );
            }

            if (!marcaExiste)
            {
                ModelState.AddModelError(
                    "MarcaId",
                    "Selecciona una marca válida."
                );
            }

            // La subcategoría es opcional
            if (producto.SubcategoriaId.HasValue)
            {
                bool subcategoriaValida =
                    await _context.SubcategoriasProductos
                        .AnyAsync(s =>
                            s.SubcategoriaId ==
                                producto.SubcategoriaId.Value &&
                            s.CategoriaId == producto.CategoriaId &&
                            s.IsActive
                        );

                if (!subcategoriaValida)
                {
                    ModelState.AddModelError(
                        "SubcategoriaId",
                        "La subcategoría no pertenece a la categoría seleccionada."
                    );
                }
            }

            // El modelo es opcional.
            // Si se selecciona, debe pertenecer a la marca.
            if (producto.ModeloId.HasValue)
            {
                bool modeloValido =
                    await _context.Modelos.AnyAsync(m =>
                        m.ModeloId == producto.ModeloId.Value &&
                        m.MarcaId == producto.MarcaId &&
                        m.IsActive
                    );

                if (!modeloValido)
                {
                    ModelState.AddModelError(
                        "ModeloId",
                        "El modelo seleccionado no pertenece a la marca elegida."
                    );
                }
            }

            return ModelState.IsValid;
        }

        // GET: Productos
        public async Task<IActionResult> Index()
        {
            var productos = await _context.Productos
                .AsNoTracking()
                .Include(p => p.Categoria)
                .Include(p => p.Marca)
                .Include(p => p.Modelo)
                .OrderBy(p => p.Nombre)
                .ToListAsync();

            return View(productos);
        }

        // GET: Productos/Details/5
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
                .FirstOrDefaultAsync(p => p.ProductoId == id);

            if (producto == null)
                return NotFound();

            return View(producto);
        }

        // GET: Productos/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasAsync();

            return View();
        }

        // GET: Productos/ModelosPorMarca
        // Devuelve únicamente los modelos de la marca seleccionada
        [HttpGet]
        public async Task<IActionResult> ModelosPorMarca(int marcaId)
        {
            bool marcaExiste = await _context.Marcas.AnyAsync(m =>
                m.MarcaId == marcaId &&
                m.IsActive
            );

            if (!marcaExiste)
                return Json(new List<object>());

            var modelos = await _context.Modelos
                .AsNoTracking()
                .Where(m =>
                    m.MarcaId == marcaId &&
                    m.IsActive
                )
                .OrderBy(m => m.Nombre)
                .Select(m => new
                {
                    id = m.ModeloId,
                    nombre = m.Nombre
                })
                .ToListAsync();

            return Json(modelos);
        }

        // POST: Productos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("CategoriaId,SubcategoriaId,MarcaId,ModeloId,Nombre,Descripcion,PrecioVenta,CostoCompra,GarantiaMeses")]
            Producto producto)
        {
            LimpiarValidacionNavegaciones();

            await RelacionesValidasAsync(producto);

            if (ModelState.IsValid)
            {
                producto.IsActive = true;
                producto.Estado = "Activo";

                producto.DateCreate = DateTimeOffset.Now;
                producto.IdUserCreate = ObtenerUsuarioId();

                _context.Productos.Add(producto);

                await _context.SaveChangesAsync();

                TempData["Mensaje"] =
                    $"El producto '{producto.Nombre}' fue registrado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            await CargarListasAsync(
                producto.MarcaId,
                producto.ModeloId
            );

            return View(producto);
        }

        // GET: Productos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var producto = await _context.Productos.FindAsync(id);

            if (producto == null)
                return NotFound();

            await CargarListasAsync(
                producto.MarcaId,
                producto.ModeloId
            );

            return View(producto);
        }

        // POST: Productos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("ProductoId,CategoriaId,SubcategoriaId,MarcaId,ModeloId,Nombre,Descripcion,PrecioVenta,CostoCompra,GarantiaMeses,Estado")]
            Producto datos)
        {
            if (id != datos.ProductoId)
                return NotFound();

            LimpiarValidacionNavegaciones();

            await RelacionesValidasAsync(datos);

            if (ModelState.IsValid)
            {
                var producto = await _context.Productos.FindAsync(id);

                if (producto == null)
                    return NotFound();

                producto.CategoriaId = datos.CategoriaId;
                producto.SubcategoriaId = datos.SubcategoriaId;
                producto.MarcaId = datos.MarcaId;
                producto.ModeloId = datos.ModeloId;
                producto.Nombre = datos.Nombre;
                producto.Descripcion = datos.Descripcion;
                producto.PrecioVenta = datos.PrecioVenta;
                producto.CostoCompra = datos.CostoCompra;
                producto.GarantiaMeses = datos.GarantiaMeses;
                producto.Estado = datos.Estado;

                producto.IdUserUpdate = ObtenerUsuarioId();
                producto.DateUpdate = DateTimeOffset.Now;

                await _context.SaveChangesAsync();

                TempData["Mensaje"] =
                    $"El producto '{producto.Nombre}' fue actualizado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            await CargarListasAsync(
                datos.MarcaId,
                datos.ModeloId
            );

            return View(datos);
        }

        // GET: Productos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var producto = await _context.Productos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductoId == id);

            if (producto == null)
                return NotFound();

            return View(producto);
        }

        // POST: Productos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var producto = await _context.Productos.FindAsync(id);

            if (producto == null)
                return NotFound();

            // Baja lógica
            producto.IsActive = false;
            producto.IdUserDelete = ObtenerUsuarioId();
            producto.DateDelete = DateTimeOffset.Now;

            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                $"El producto '{producto.Nombre}' fue desactivado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        // POST: Productos/CambiarEstado
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            var producto = await _context.Productos
                .FirstOrDefaultAsync(p => p.ProductoId == id);

            if (producto == null)
            {
                TempData["Mensaje"] = "No se encontró el producto.";
                return RedirectToAction(nameof(Index));
            }

            int? usuarioId = ObtenerUsuarioId();

            if (producto.IsActive)
            {
                producto.IsActive = false;
                producto.IdUserDelete = usuarioId;
                producto.DateDelete = DateTimeOffset.Now;
            }
            else
            {
                producto.IsActive = true;
                producto.IdUserDelete = null;
                producto.DateDelete = null;
                producto.IdUserUpdate = usuarioId;
                producto.DateUpdate = DateTimeOffset.Now;
            }

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = producto.IsActive
                ? $"El producto '{producto.Nombre}' fue activado correctamente."
                : $"El producto '{producto.Nombre}' fue desactivado correctamente.";

            return RedirectToAction(nameof(Index));
        }
    }
}
