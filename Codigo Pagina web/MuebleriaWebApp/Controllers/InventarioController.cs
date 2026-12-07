
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Data;
using MuebleriaWebApp.Models;

public class InventarioController : Controller
{
    private readonly TiendaMueblesContext _context;

    public InventarioController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: Inventario
    public async Task<IActionResult> Index()
    {
        var inventarios = await _context.Inventarios
            .Include(i => i.Almacen)
            .Include(i => i.Ubicacion)
            .Include(i => i.Variante)
                .ThenInclude(v => v.Producto)
            .OrderBy(i => i.Almacen.Nombre)
            .ToListAsync();

        return View(inventarios);
    }

    // GET: Inventario/Details/5
    public async Task<IActionResult> Details(int? inventarioid)
    {
        if (inventarioid == null)
            return NotFound();

        var inventario = await _context.Inventarios
            .Include(i => i.Almacen)
            .Include(i => i.Ubicacion)
            .Include(i => i.Variante)
                .ThenInclude(v => v.Producto)
            .Include(i => i.IdUserCreateNavigation)
            .Include(i => i.IdUserUpdateNavigation)
            .Include(i => i.IdUserDeleteNavigation)
            .FirstOrDefaultAsync(i => i.InventarioId == inventarioid);

        if (inventario == null)
            return NotFound();

        return View(inventario);
    }

    // GET: Inventario/Create
    public async Task<IActionResult> Create()
    {
        await CargarListas();

        var inventario = new Inventario
        {
            CantidadDisponible = 0,
            CantidadReservada = 0,
            StockMinimo = 0,
            UltimaActualizacion = DateTime.Now,
            DateCreate = DateTimeOffset.Now,
            IsActive = true
        };

        return View(inventario);
    }

    // POST: Inventario/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("AlmacenId,UbicacionId,VarianteId,CantidadDisponible,CantidadReservada,StockMinimo")]
        Inventario inventario)
    {
        IgnorarValidacionNavegaciones();

        ValidarCantidades(inventario);
        await ValidarRelaciones(inventario);

        bool duplicado = await _context.Inventarios.AnyAsync(i =>
            i.AlmacenId == inventario.AlmacenId &&
            i.VarianteId == inventario.VarianteId);

        if (duplicado)
        {
            ModelState.AddModelError(
                nameof(inventario.VarianteId),
                "Ya existe un registro de esta variante en el almacén seleccionado.");
        }

        if (!ModelState.IsValid)
        {
            await CargarListas(
                inventario.AlmacenId,
                inventario.UbicacionId,
                inventario.VarianteId);

            return View(inventario);
        }

        var ahora = DateTimeOffset.Now;

        inventario.UltimaActualizacion = ahora.LocalDateTime;
        inventario.DateCreate = ahora;
        inventario.IsActive = true;

        _context.Inventarios.Add(inventario);

        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "El inventario se registró correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // GET: Inventario/Edit/5
    public async Task<IActionResult> Edit(int? inventarioid)
    {
        if (inventarioid == null)
            return NotFound();

        var inventario = await _context.Inventarios
            .FirstOrDefaultAsync(i => i.InventarioId == inventarioid);

        if (inventario == null)
            return NotFound();

        await CargarListas(
            inventario.AlmacenId,
            inventario.UbicacionId,
            inventario.VarianteId);

        return View(inventario);
    }

    // POST: Inventario/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        [Bind("InventarioId,AlmacenId,UbicacionId,VarianteId,CantidadDisponible,CantidadReservada,StockMinimo,IsActive")]
        Inventario datos)
    {
        IgnorarValidacionNavegaciones();

        var inventario = await _context.Inventarios
            .FirstOrDefaultAsync(i => i.InventarioId == datos.InventarioId);

        if (inventario == null)
            return NotFound();

        ValidarCantidades(datos);
        await ValidarRelaciones(datos);

        bool duplicado = await _context.Inventarios.AnyAsync(i =>
            i.InventarioId != datos.InventarioId &&
            i.AlmacenId == datos.AlmacenId &&
            i.VarianteId == datos.VarianteId);

        if (duplicado)
        {
            ModelState.AddModelError(
                nameof(datos.VarianteId),
                "Esta variante ya está registrada en el almacén seleccionado.");
        }

        if (!ModelState.IsValid)
        {
            await CargarListas(
                datos.AlmacenId,
                datos.UbicacionId,
                datos.VarianteId);

            return View(datos);
        }

        inventario.AlmacenId = datos.AlmacenId;
        inventario.UbicacionId = datos.UbicacionId;
        inventario.VarianteId = datos.VarianteId;
        inventario.CantidadDisponible = datos.CantidadDisponible;
        inventario.CantidadReservada = datos.CantidadReservada;
        inventario.StockMinimo = datos.StockMinimo;
        inventario.IsActive = datos.IsActive;

        inventario.UltimaActualizacion = DateTime.Now;
        inventario.DateUpdate = DateTimeOffset.Now;

        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "El inventario se actualizó correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // POST: Inventario/CambiarEstado/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int inventarioid)
    {
        var inventario = await _context.Inventarios
            .FirstOrDefaultAsync(i => i.InventarioId == inventarioid);

        if (inventario == null)
            return NotFound();

        inventario.IsActive = !inventario.IsActive;
        inventario.DateUpdate = DateTimeOffset.Now;
        inventario.UltimaActualizacion = DateTime.Now;

        if (!inventario.IsActive)
            inventario.DateDelete = DateTimeOffset.Now;
        else
            inventario.DateDelete = null;

        await _context.SaveChangesAsync();

        TempData["Mensaje"] = inventario.IsActive
            ? "El registro de inventario fue activado."
            : "El registro de inventario fue desactivado.";

        return RedirectToAction(nameof(Index));
    }

    // GET: Inventario/Delete/5
    public async Task<IActionResult> Delete(int? inventarioid)
    {
        if (inventarioid == null)
            return NotFound();

        var inventario = await _context.Inventarios
            .Include(i => i.Almacen)
            .Include(i => i.Ubicacion)
            .Include(i => i.Variante)
                .ThenInclude(v => v.Producto)
            .FirstOrDefaultAsync(i => i.InventarioId == inventarioid);

        if (inventario == null)
            return NotFound();

        return View(inventario);
    }

    // POST: Inventario/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int inventarioid)
    {
        var inventario = await _context.Inventarios
            .FirstOrDefaultAsync(i => i.InventarioId == inventarioid);

        if (inventario == null)
            return NotFound();

        // Baja lógica: no se elimina físicamente.
        inventario.IsActive = false;
        inventario.DateDelete = DateTimeOffset.Now;
        inventario.DateUpdate = DateTimeOffset.Now;
        inventario.UltimaActualizacion = DateTime.Now;

        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "El registro de inventario fue dado de baja.";

        return RedirectToAction(nameof(Index));
    }

    // Cargar listas desplegables
    private async Task CargarListas(
        int? almacenSeleccionado = null,
        int? ubicacionSeleccionada = null,
        int? varianteSeleccionada = null)
    {
        var almacenes = await _context.Almacenes
            .Where(a => a.IsActive || a.AlmacenId == almacenSeleccionado)
            .OrderBy(a => a.Nombre)
            .ToListAsync();

        var ubicaciones = await _context.UbicacionesAlmacens
            .Where(u => u.IsActive || u.UbicacionId == ubicacionSeleccionada)
            .OrderBy(u => u.Codigo)
            .ToListAsync();

        var variantes = await _context.VariantesProductos
            .Where(v => v.IsActive || v.VarianteId == varianteSeleccionada)
            .OrderBy(v => v.Sku)
            .ToListAsync();

        ViewBag.AlmacenId = new SelectList(
            almacenes,
            "AlmacenId",
            "Nombre",
            almacenSeleccionado);

        ViewBag.UbicacionId = new SelectList(
            ubicaciones,
            "UbicacionId",
            "Codigo",
            ubicacionSeleccionada);

        ViewBag.VarianteId = new SelectList(
            variantes,
            "VarianteId",
            "Sku",
            varianteSeleccionada);
    }

    // Ignorar validación de propiedades de navegación
    private void IgnorarValidacionNavegaciones()
    {
        ModelState.Remove(nameof(Inventario.Almacen));
        ModelState.Remove(nameof(Inventario.Ubicacion));
        ModelState.Remove(nameof(Inventario.Variante));

        ModelState.Remove(nameof(Inventario.IdUserCreateNavigation));
        ModelState.Remove(nameof(Inventario.IdUserUpdateNavigation));
        ModelState.Remove(nameof(Inventario.IdUserDeleteNavigation));

        ModelState.Remove(nameof(Inventario.MovimientosInventarios));
    }

    // Validar cantidades
    private void ValidarCantidades(Inventario inventario)
    {
        if (inventario.CantidadDisponible < 0)
        {
            ModelState.AddModelError(
                nameof(inventario.CantidadDisponible),
                "La cantidad disponible no puede ser negativa.");
        }

        if (inventario.CantidadReservada < 0)
        {
            ModelState.AddModelError(
                nameof(inventario.CantidadReservada),
                "La cantidad reservada no puede ser negativa.");
        }

        if (inventario.StockMinimo < 0)
        {
            ModelState.AddModelError(
                nameof(inventario.StockMinimo),
                "El stock mínimo no puede ser negativo.");
        }
    }

    // Validar relaciones entre almacén y ubicación
    private async Task ValidarRelaciones(Inventario inventario)
    {
        bool almacenExiste = await _context.Almacenes.AnyAsync(a =>
            a.AlmacenId == inventario.AlmacenId &&
            a.IsActive);

        if (!almacenExiste)
        {
            ModelState.AddModelError(
                nameof(inventario.AlmacenId),
                "Selecciona un almacén activo válido.");
        }

        bool varianteExiste = await _context.VariantesProductos.AnyAsync(v =>
            v.VarianteId == inventario.VarianteId &&
            v.IsActive);

        if (!varianteExiste)
        {
            ModelState.AddModelError(
                nameof(inventario.VarianteId),
                "Selecciona una variante de producto activa.");
        }

        if (inventario.UbicacionId.HasValue)
        {
            bool ubicacionValida = await _context.UbicacionesAlmacens.AnyAsync(u =>
                u.UbicacionId == inventario.UbicacionId.Value &&
                u.AlmacenId == inventario.AlmacenId &&
                u.IsActive);

            if (!ubicacionValida)
            {
                ModelState.AddModelError(
                    nameof(inventario.UbicacionId),
                    "La ubicación debe pertenecer al almacén seleccionado y estar activa.");
            }
        }
    }
}
