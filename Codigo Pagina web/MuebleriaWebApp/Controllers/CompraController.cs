using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using MuebleriaWebApp.Data;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.ViewModels;

namespace MuebleriaWebApp.Controllers
{
    public class CompraController : Controller
    {
        private readonly TiendaMueblesContext _context;

        public CompraController(TiendaMueblesContext context)
        {
            _context = context;
        }

        // LISTADO
        public async Task<IActionResult> Index()
        {
            var compras = await _context.Compras
                .Include(c => c.Proveedor)
                .Include(c => c.Empleado)
                    .ThenInclude(e => e.EmpleadoNavigation)
                .Include(c => c.Almacen)
                .Include(c => c.DetalleCompras)
                .Where(c => c.IsActive)
                .OrderByDescending(c => c.FechaCompra)
                .ToListAsync();

            return View(compras);
        }

        // CREAR - GET
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var modelo = new CompraViewModel
            {
                FechaCompra = DateTime.Now,
                Estado = "Pendiente"
            };

            await CargarListas(modelo);
            return View(modelo);
        }

        // CREAR - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CompraViewModel modelo)
        {
            modelo.Detalles = modelo.Detalles?
                .Where(d => d.VarianteId > 0)
                .ToList() ?? new List<DetalleCompraViewModel>();

            if (!modelo.Detalles.Any())
            {
                ModelState.AddModelError("", "Agrega al menos un producto a la compra.");
            }

            await ValidarRelaciones(modelo);

            if (!ModelState.IsValid)
            {
                await CargarListas(modelo);
                return View(modelo);
            }

            using var transaccion = await _context.Database.BeginTransactionAsync();

            try
            {
                var subtotal = modelo.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario);
                var impuesto = modelo.Impuesto;
                var total = subtotal + impuesto;

                var usuarioId = ObtenerUsuarioId();

                var compra = new Compra
                {
                    ProveedorId = modelo.ProveedorId,
                    EmpleadoId = modelo.EmpleadoId,
                    AlmacenId = modelo.AlmacenId,
                    FechaCompra = modelo.FechaCompra,
                    FechaEntregaEstimada = modelo.FechaEntregaEstimada,
                    Subtotal = subtotal,
                    Impuesto = impuesto,
                    Total = total,
                    Estado = modelo.Estado,
                    IdUserCreate = usuarioId,
                    DateCreate = DateTimeOffset.UtcNow,
                    IsActive = true
                };

                _context.Compras.Add(compra);
                await _context.SaveChangesAsync();

                foreach (var detalleModelo in modelo.Detalles)
                {
                    var detalle = new DetalleCompra
                    {
                        CompraId = compra.CompraId,
                        VarianteId = detalleModelo.VarianteId,
                        Cantidad = detalleModelo.Cantidad,
                        PrecioUnitario = detalleModelo.PrecioUnitario,
                        Subtotal = detalleModelo.Cantidad * detalleModelo.PrecioUnitario,
                        IdUserCreate = usuarioId,
                        DateCreate = DateTimeOffset.UtcNow,
                        IsActive = true
                    };

                    _context.DetalleCompras.Add(detalle);
                }

                await _context.SaveChangesAsync();
                await transaccion.CommitAsync();

                TempData["Mensaje"] = "La compra se registró correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                await transaccion.RollbackAsync();
                ModelState.AddModelError("", "Ocurrió un error al registrar la compra.");
                await CargarListas(modelo);
                return View(modelo);
            }
        }

        // DETALLES
        [HttpGet]
        public async Task<IActionResult> Details(int? compraid)
        {
            if (compraid == null)
                return NotFound();

            var compra = await _context.Compras
                .Include(c => c.Proveedor)
                .Include(c => c.Empleado)
                    .ThenInclude(e => e.EmpleadoNavigation)
                .Include(c => c.Almacen)
                .Include(c => c.DetalleCompras.Where(d => d.IsActive))
                    .ThenInclude(d => d.Variante)
                        .ThenInclude(v => v.Producto)
                .FirstOrDefaultAsync(c => c.CompraId == compraid);

            if (compra == null)
                return NotFound();

            return View(compra);
        }

        // EDITAR - GET
        [HttpGet]
        public async Task<IActionResult> Edit(int? compraid)
        {
            if (compraid == null)
                return NotFound();

            var compra = await _context.Compras
                .Include(c => c.DetalleCompras.Where(d => d.IsActive))
                .FirstOrDefaultAsync(c => c.CompraId == compraid && c.IsActive);

            if (compra == null)
                return NotFound();

            var modelo = new CompraViewModel
            {
                CompraId = compra.CompraId,
                ProveedorId = compra.ProveedorId,
                EmpleadoId = compra.EmpleadoId,
                AlmacenId = compra.AlmacenId,
                FechaCompra = compra.FechaCompra,
                FechaEntregaEstimada = compra.FechaEntregaEstimada,
                Estado = compra.Estado,
                Impuesto = compra.Impuesto ?? 0,
                Detalles = compra.DetalleCompras
                    .Select(d => new DetalleCompraViewModel
                    {
                        VarianteId = d.VarianteId,
                        Cantidad = d.Cantidad,
                        PrecioUnitario = d.PrecioUnitario
                    })
                    .ToList()
            };

            if (!modelo.Detalles.Any())
                modelo.Detalles.Add(new DetalleCompraViewModel());

            await CargarListas(modelo);
            return View(modelo);
        }

        // EDITAR - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int compraid, CompraViewModel modelo)
        {
            if (compraid != modelo.CompraId)
                return NotFound();

            modelo.Detalles = modelo.Detalles?
                .Where(d => d.VarianteId > 0)
                .ToList() ?? new List<DetalleCompraViewModel>();

            if (!modelo.Detalles.Any())
            {
                ModelState.AddModelError("", "Agrega al menos un producto a la compra.");
            }

            await ValidarRelaciones(modelo);

            if (!ModelState.IsValid)
            {
                await CargarListas(modelo);
                return View(modelo);
            }

            var compra = await _context.Compras
                .Include(c => c.DetalleCompras)
                .FirstOrDefaultAsync(c => c.CompraId == compraid && c.IsActive);

            if (compra == null)
                return NotFound();

            using var transaccion = await _context.Database.BeginTransactionAsync();

            try
            {
                var usuarioId = ObtenerUsuarioId();
                var ahora = DateTimeOffset.UtcNow;

                compra.ProveedorId = modelo.ProveedorId;
                compra.EmpleadoId = modelo.EmpleadoId;
                compra.AlmacenId = modelo.AlmacenId;
                compra.FechaCompra = modelo.FechaCompra;
                compra.FechaEntregaEstimada = modelo.FechaEntregaEstimada;
                compra.Estado = modelo.Estado;
                compra.Subtotal = modelo.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario);
                compra.Impuesto = modelo.Impuesto;
                compra.Total = compra.Subtotal + modelo.Impuesto;
                compra.IdUserUpdate = usuarioId;
                compra.DateUpdate = ahora;

                // Se conservan los detalles anteriores como historial.
                foreach (var detalleAnterior in compra.DetalleCompras.Where(d => d.IsActive))
                {
                    detalleAnterior.IsActive = false;
                    detalleAnterior.IdUserDelete = usuarioId;
                    detalleAnterior.DateDelete = ahora;
                }

                foreach (var detalleModelo in modelo.Detalles)
                {
                    var nuevoDetalle = new DetalleCompra
                    {
                        CompraId = compra.CompraId,
                        VarianteId = detalleModelo.VarianteId,
                        Cantidad = detalleModelo.Cantidad,
                        PrecioUnitario = detalleModelo.PrecioUnitario,
                        Subtotal = detalleModelo.Cantidad * detalleModelo.PrecioUnitario,
                        IdUserCreate = usuarioId,
                        DateCreate = ahora,
                        IsActive = true
                    };

                    _context.DetalleCompras.Add(nuevoDetalle);
                }

                await _context.SaveChangesAsync();
                await transaccion.CommitAsync();

                TempData["Mensaje"] = "La compra se actualizó correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                await transaccion.RollbackAsync();
                ModelState.AddModelError("", "Ocurrió un error al actualizar la compra.");
                await CargarListas(modelo);
                return View(modelo);
            }
        }

        // ELIMINAR - GET
        [HttpGet]
        public async Task<IActionResult> Delete(int? compraid)
        {
            if (compraid == null)
                return NotFound();

            var compra = await _context.Compras
                .Include(c => c.Proveedor)
                .Include(c => c.Almacen)
                .FirstOrDefaultAsync(c => c.CompraId == compraid && c.IsActive);

            if (compra == null)
                return NotFound();

            return View(compra);
        }

        // ELIMINAR - POST (BAJA LÓGICA)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int compraid)
        {
            var compra = await _context.Compras
                .FirstOrDefaultAsync(c => c.CompraId == compraid && c.IsActive);

            if (compra == null)
                return NotFound();

            var usuarioId = ObtenerUsuarioId();
            var ahora = DateTimeOffset.UtcNow;

            compra.IsActive = false;
            compra.IdUserDelete = usuarioId;
            compra.DateDelete = ahora;

            var detalles = await _context.DetalleCompras
                .Where(d => d.CompraId == compraid && d.IsActive)
                .ToListAsync();

            foreach (var detalle in detalles)
            {
                detalle.IsActive = false;
                detalle.IdUserDelete = usuarioId;
                detalle.DateDelete = ahora;
            }

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "La compra se desactivó correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // LISTAS PARA LOS SELECT
        private async Task CargarListas(CompraViewModel modelo)
        {
            ViewBag.Proveedores = new SelectList(
                await _context.Proveedores
                    .Where(p => p.IsActive)
                    .OrderBy(p => p.Nombre)
                    .ToListAsync(),
                "ProveedorId",
                "Nombre",
                modelo.ProveedorId
            );

            var empleados = await _context.Empleados
                .Include(e => e.EmpleadoNavigation)
                .Where(e => e.IsActive)
                .ToListAsync();

            ViewBag.Empleados = new SelectList(
                empleados.Select(e => new
                {
                    e.EmpleadoId,
                    NombreCompleto = e.EmpleadoNavigation.Nombre + " " +
                                     e.EmpleadoNavigation.ApellidoPaterno + " " +
                                     e.EmpleadoNavigation.ApellidoMaterno
                }),
                "EmpleadoId",
                "NombreCompleto",
                modelo.EmpleadoId
            );

            ViewBag.Almacenes = new SelectList(
                await _context.Almacenes
                    .Where(a => a.IsActive)
                    .OrderBy(a => a.Nombre)
                    .ToListAsync(),
                "AlmacenId",
                "Nombre",
                modelo.AlmacenId
            );

            var variantes = await _context.VariantesProductos
                .Where(v => v.IsActive)
                .OrderBy(v => v.Sku)
                .ToListAsync();

            ViewBag.Variantes = new SelectList(
                variantes,
                "VarianteId",
                "Sku"
            );

            ViewBag.Estados = new SelectList(
                new[] { "Pendiente", "En proceso", "Recibida", "Cancelada" },
                modelo.Estado
            );
        }

        // VALIDAR QUE LAS RELACIONES EXISTAN Y ESTÉN ACTIVAS
        private async Task ValidarRelaciones(CompraViewModel modelo)
        {
            if (!await _context.Proveedores.AnyAsync(p =>
                p.ProveedorId == modelo.ProveedorId && p.IsActive))
            {
                ModelState.AddModelError(nameof(modelo.ProveedorId),
                    "El proveedor seleccionado no está disponible.");
            }

            if (!await _context.Empleados.AnyAsync(e =>
                e.EmpleadoId == modelo.EmpleadoId && e.IsActive))
            {
                ModelState.AddModelError(nameof(modelo.EmpleadoId),
                    "El empleado seleccionado no está disponible.");
            }

            if (!await _context.Almacenes.AnyAsync(a =>
                a.AlmacenId == modelo.AlmacenId && a.IsActive))
            {
                ModelState.AddModelError(nameof(modelo.AlmacenId),
                    "El almacén seleccionado no está disponible.");
            }

            var idsVariantes = modelo.Detalles
                .Select(d => d.VarianteId)
                .Distinct()
                .ToList();

            var variantesActivas = await _context.VariantesProductos
                .Where(v => idsVariantes.Contains(v.VarianteId) && v.IsActive)
                .Select(v => v.VarianteId)
                .ToListAsync();

            if (variantesActivas.Count != idsVariantes.Count)
            {
                ModelState.AddModelError(nameof(modelo.Detalles),
                    "Una o más variantes seleccionadas no están disponibles.");
            }
        }

        private int? ObtenerUsuarioId()
        {
            var valor = User.FindFirstValue(ClaimTypes.NameIdentifier);

            return int.TryParse(valor, out var id) ? id : null;
        }
    }
}