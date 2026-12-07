
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class DetalleVentumController : Controller
{
    private readonly TiendaMueblesContext _context;

    public DetalleVentumController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: DETALLEVENTUMS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.DetalleVenta.ToListAsync());
    }

    // GET: DETALLEVENTUMS/Details/5
    public async Task<IActionResult> Details(int? detalleventaid)
    {
        if (detalleventaid == null)
        {
            return NotFound();
        }

        var detalleventum = await _context.DetalleVenta
            .FirstOrDefaultAsync(m => m.DetalleVentaId == detalleventaid);
        if (detalleventum == null)
        {
            return NotFound();
        }

        return View(detalleventum);
    }

    // GET: DETALLEVENTUMS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: DETALLEVENTUMS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("DetalleVentaId,VentaId,VarianteId,Cantidad,PrecioUnitario,Descuento,Subtotal,ImpuestoId,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,DetalleDevolucions,DetalleEnvios,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Impuesto,Variante,Venta")] DetalleVentum detalleventum)
    {
        if (ModelState.IsValid)
        {
            _context.Add(detalleventum);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(detalleventum);
    }

    // GET: DETALLEVENTUMS/Edit/5
    public async Task<IActionResult> Edit(int? detalleventaid)
    {
        if (detalleventaid == null)
        {
            return NotFound();
        }

        var detalleventum = await _context.DetalleVenta.FindAsync(detalleventaid);
        if (detalleventum == null)
        {
            return NotFound();
        }
        return View(detalleventum);
    }

    // POST: DETALLEVENTUMS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? detalleventaid, [Bind("DetalleVentaId,VentaId,VarianteId,Cantidad,PrecioUnitario,Descuento,Subtotal,ImpuestoId,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,DetalleDevolucions,DetalleEnvios,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Impuesto,Variante,Venta")] DetalleVentum detalleventum)
    {
        if (detalleventaid != detalleventum.DetalleVentaId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(detalleventum);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DetalleVentumExists(detalleventum.DetalleVentaId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(detalleventum);
    }

    // GET: DETALLEVENTUMS/Delete/5
    public async Task<IActionResult> Delete(int? detalleventaid)
    {
        if (detalleventaid == null)
        {
            return NotFound();
        }

        var detalleventum = await _context.DetalleVenta
            .FirstOrDefaultAsync(m => m.DetalleVentaId == detalleventaid);
        if (detalleventum == null)
        {
            return NotFound();
        }

        return View(detalleventum);
    }

    // POST: DETALLEVENTUMS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? detalleventaid)
    {
        var detalleventum = await _context.DetalleVenta.FindAsync(detalleventaid);
        if (detalleventum != null)
        {
            _context.DetalleVenta.Remove(detalleventum);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool DetalleVentumExists(int? detalleventaid)
    {
        return _context.DetalleVenta.Any(e => e.DetalleVentaId == detalleventaid);
    }
}
