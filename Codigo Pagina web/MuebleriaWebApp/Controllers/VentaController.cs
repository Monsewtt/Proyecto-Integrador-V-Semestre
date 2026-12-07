
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Data;
using MuebleriaWebApp.Models;

public class VentaController : Controller
{
    private readonly TiendaMueblesContext _context;

    public VentaController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: Venta
    public async Task<IActionResult> Index()
    {
        var ventas = await _context.Ventas
            .Include(v => v.Cliente)
                .ThenInclude(c => c.ClienteNavigation)
            .Include(v => v.Empleado)
                .ThenInclude(e => e.EmpleadoNavigation)
            .Include(v => v.Sucursal)
            .OrderByDescending(v => v.FechaVenta)
            .ToListAsync();

        return View(ventas);
    }

    // GET: Venta/Details/5
    public async Task<IActionResult> Details(int? ventaid)
    {
        if (ventaid == null)
            return NotFound();

        var venta = await _context.Ventas
            .Include(v => v.Cliente)
                .ThenInclude(c => c.ClienteNavigation)
            .Include(v => v.Empleado)
                .ThenInclude(e => e.EmpleadoNavigation)
            .Include(v => v.Sucursal)
            .Include(v => v.DetalleVenta)
                .ThenInclude(d => d.Variante)
                    .ThenInclude(v => v.Producto)
            .Include(v => v.Pagos)
            .Include(v => v.Factura)
            .FirstOrDefaultAsync(v => v.VentaId == ventaid);

        if (venta == null)
            return NotFound();

        return View(venta);
    }

    // GET: Venta/Create
    public async Task<IActionResult> Create()
    {
        await CargarListas();

        var venta = new Venta
        {
            FechaVenta = DateTime.Now,
            Subtotal = 0,
            Descuento = 0,
            Impuesto = 0,
            Total = 0,
            Estado = "Pendiente",
            DateCreate = DateTimeOffset.Now,
            IsActive = true
        };

        return View(venta);
    }

    // POST: Venta/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("ClienteId,EmpleadoId,SucursalId,FechaVenta,Subtotal,Descuento,Impuesto,Total,Estado")]
        Venta venta)
    {
        IgnorarValidacionNavegaciones();

        await ValidarRelaciones(venta);
        ValidarImportes(venta);

        if (!ModelState.IsValid)
        {
            await CargarListas(
                venta.ClienteId,
                venta.EmpleadoId,
                venta.SucursalId);

            return View(venta);
        }

        venta.DateCreate = DateTimeOffset.Now;
        venta.IsActive = true;

        _context.Ventas.Add(venta);

        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "La venta se registró correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // GET: Venta/Edit/5
    public async Task<IActionResult> Edit(int? ventaid)
    {
        if (ventaid == null)
            return NotFound();

        var venta = await _context.Ventas
            .FirstOrDefaultAsync(v => v.VentaId == ventaid);

        if (venta == null)
            return NotFound();

        await CargarListas(
            venta.ClienteId,
            venta.EmpleadoId,
            venta.SucursalId);

        return View(venta);
    }

    // POST: Venta/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        [Bind("VentaId,ClienteId,EmpleadoId,SucursalId,FechaVenta,Subtotal,Descuento,Impuesto,Total,Estado,IsActive")]
        Venta datos)
    {
        IgnorarValidacionNavegaciones();

        var venta = await _context.Ventas
            .FirstOrDefaultAsync(v => v.VentaId == datos.VentaId);

        if (venta == null)
            return NotFound();

        await ValidarRelaciones(datos);
        ValidarImportes(datos);

        if (!ModelState.IsValid)
        {
            await CargarListas(
                datos.ClienteId,
                datos.EmpleadoId,
                datos.SucursalId);

            return View(datos);
        }

        venta.ClienteId = datos.ClienteId;
        venta.EmpleadoId = datos.EmpleadoId;
        venta.SucursalId = datos.SucursalId;
        venta.FechaVenta = datos.FechaVenta;
        venta.Subtotal = datos.Subtotal;
        venta.Descuento = datos.Descuento;
        venta.Impuesto = datos.Impuesto;
        venta.Total = datos.Total;
        venta.Estado = datos.Estado;
        venta.IsActive = datos.IsActive;
        venta.DateUpdate = DateTimeOffset.Now;

        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "La venta se actualizó correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // POST: Venta/CambiarEstado/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int ventaid)
    {
        var venta = await _context.Ventas
            .FirstOrDefaultAsync(v => v.VentaId == ventaid);

        if (venta == null)
            return NotFound();

        venta.IsActive = !venta.IsActive;
        venta.DateUpdate = DateTimeOffset.Now;

        if (!venta.IsActive)
            venta.DateDelete = DateTimeOffset.Now;
        else
            venta.DateDelete = null;

        await _context.SaveChangesAsync();

        TempData["Mensaje"] = venta.IsActive
            ? "La venta fue activada."
            : "La venta fue desactivada.";

        return RedirectToAction(nameof(Index));
    }

    // GET: Venta/Delete/5
    public async Task<IActionResult> Delete(int? ventaid)
    {
        if (ventaid == null)
            return NotFound();

        var venta = await _context.Ventas
            .Include(v => v.Cliente)
                .ThenInclude(c => c.ClienteNavigation)
            .Include(v => v.Empleado)
                .ThenInclude(e => e.EmpleadoNavigation)
            .Include(v => v.Sucursal)
            .FirstOrDefaultAsync(v => v.VentaId == ventaid);

        if (venta == null)
            return NotFound();

        return View(venta);
    }

    // POST: Venta/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int ventaid)
    {
        var venta = await _context.Ventas
            .FirstOrDefaultAsync(v => v.VentaId == ventaid);

        if (venta == null)
            return NotFound();

        venta.IsActive = false;
        venta.DateDelete = DateTimeOffset.Now;
        venta.DateUpdate = DateTimeOffset.Now;

        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "La venta fue dada de baja correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // Cargar listas desplegables
    private async Task CargarListas(
        int? clienteSeleccionado = null,
        int? empleadoSeleccionado = null,
        int? sucursalSeleccionada = null)
    {
        var clientes = await _context.Clientes
            .Include(c => c.ClienteNavigation)
            .Where(c => c.IsActive || c.ClienteId == clienteSeleccionado)
            .OrderBy(c => c.ClienteNavigation.Nombre)
            .ToListAsync();

        var empleados = await _context.Empleados
            .Include(e => e.EmpleadoNavigation)
            .Where(e => e.IsActive || e.EmpleadoId == empleadoSeleccionado)
            .OrderBy(e => e.EmpleadoNavigation.Nombre)
            .ToListAsync();

        var sucursales = await _context.Sucursales
            .Where(s => s.IsActive || s.SucursalId == sucursalSeleccionada)
            .OrderBy(s => s.Nombre)
            .ToListAsync();

        ViewBag.ClienteId = new SelectList(
            clientes.Select(c => new
            {
                c.ClienteId,
                NombreCompleto = c.ClienteNavigation.Nombre + " " +
                                 c.ClienteNavigation.ApellidoPaterno + " " +
                                 (c.ClienteNavigation.ApellidoMaterno ?? "")
            }),
            "ClienteId",
            "NombreCompleto",
            clienteSeleccionado);

        ViewBag.EmpleadoId = new SelectList(
            empleados.Select(e => new
            {
                e.EmpleadoId,
                NombreCompleto = e.EmpleadoNavigation.Nombre + " " +
                                 e.EmpleadoNavigation.ApellidoPaterno + " " +
                                 (e.EmpleadoNavigation.ApellidoMaterno ?? "")
            }),
            "EmpleadoId",
            "NombreCompleto",
            empleadoSeleccionado);

        ViewBag.SucursalId = new SelectList(
            sucursales,
            "SucursalId",
            "Nombre",
            sucursalSeleccionada);
    }

    // Ignorar validación de propiedades de navegación
    private void IgnorarValidacionNavegaciones()
    {
        ModelState.Remove(nameof(Venta.Cliente));
        ModelState.Remove(nameof(Venta.Empleado));
        ModelState.Remove(nameof(Venta.Sucursal));
        ModelState.Remove(nameof(Venta.CuentasPorCobrar));
        ModelState.Remove(nameof(Venta.DetalleVenta));
        ModelState.Remove(nameof(Venta.Devoluciones));
        ModelState.Remove(nameof(Venta.Envios));
        ModelState.Remove(nameof(Venta.Factura));
        ModelState.Remove(nameof(Venta.Pagos));
        ModelState.Remove(nameof(Venta.IdUserCreateNavigation));
        ModelState.Remove(nameof(Venta.IdUserUpdateNavigation));
        ModelState.Remove(nameof(Venta.IdUserDeleteNavigation));
    }

    // Validar relaciones
    private async Task ValidarRelaciones(Venta venta)
    {
        bool clienteExiste = await _context.Clientes.AnyAsync(c =>
            c.ClienteId == venta.ClienteId && c.IsActive);

        if (!clienteExiste)
        {
            ModelState.AddModelError(
                nameof(venta.ClienteId),
                "Selecciona un cliente activo.");
        }

        bool empleadoExiste = await _context.Empleados.AnyAsync(e =>
            e.EmpleadoId == venta.EmpleadoId && e.IsActive);

        if (!empleadoExiste)
        {
            ModelState.AddModelError(
                nameof(venta.EmpleadoId),
                "Selecciona un empleado activo.");
        }

        bool sucursalExiste = await _context.Sucursales.AnyAsync(s =>
            s.SucursalId == venta.SucursalId && s.IsActive);

        if (!sucursalExiste)
        {
            ModelState.AddModelError(
                nameof(venta.SucursalId),
                "Selecciona una sucursal activa.");
        }
    }

    // Validar importes
    private void ValidarImportes(Venta venta)
    {
        if (venta.Subtotal < 0)
        {
            ModelState.AddModelError(
                nameof(venta.Subtotal),
                "El subtotal no puede ser negativo.");
        }

        if (venta.Descuento < 0)
        {
            ModelState.AddModelError(
                nameof(venta.Descuento),
                "El descuento no puede ser negativo.");
        }

        if (venta.Impuesto < 0)
        {
            ModelState.AddModelError(
                nameof(venta.Impuesto),
                "El impuesto no puede ser negativo.");
        }

        if (venta.Total < 0)
        {
            ModelState.AddModelError(
                nameof(venta.Total),
                "El total no puede ser negativo.");
        }

        if (string.IsNullOrWhiteSpace(venta.Estado))
        {
            ModelState.AddModelError(
                nameof(venta.Estado),
                "El estado de la venta es obligatorio.");
        }
    }
}
