
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class DetalleCotizacionController : Controller
{
    private readonly TiendaMueblesContext _context;

    public DetalleCotizacionController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: DETALLECOTIZACIONS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.DetalleCotizacions.ToListAsync());
    }

    // GET: DETALLECOTIZACIONS/Details/5
    public async Task<IActionResult> Details(int? detallecotizacionid)
    {
        if (detallecotizacionid == null)
        {
            return NotFound();
        }

        var detallecotizacion = await _context.DetalleCotizacions
            .FirstOrDefaultAsync(m => m.DetalleCotizacionId == detallecotizacionid);
        if (detallecotizacion == null)
        {
            return NotFound();
        }

        return View(detallecotizacion);
    }

    // GET: DETALLECOTIZACIONS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: DETALLECOTIZACIONS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("DetalleCotizacionId,CotizacionId,VarianteId,Cantidad,PrecioUnitario,Subtotal,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Cotizacion,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Variante")] DetalleCotizacion detallecotizacion)
    {
        if (ModelState.IsValid)
        {
            _context.Add(detallecotizacion);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(detallecotizacion);
    }

    // GET: DETALLECOTIZACIONS/Edit/5
    public async Task<IActionResult> Edit(int? detallecotizacionid)
    {
        if (detallecotizacionid == null)
        {
            return NotFound();
        }

        var detallecotizacion = await _context.DetalleCotizacions.FindAsync(detallecotizacionid);
        if (detallecotizacion == null)
        {
            return NotFound();
        }
        return View(detallecotizacion);
    }

    // POST: DETALLECOTIZACIONS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? detallecotizacionid, [Bind("DetalleCotizacionId,CotizacionId,VarianteId,Cantidad,PrecioUnitario,Subtotal,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Cotizacion,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Variante")] DetalleCotizacion detallecotizacion)
    {
        if (detallecotizacionid != detallecotizacion.DetalleCotizacionId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(detallecotizacion);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DetalleCotizacionExists(detallecotizacion.DetalleCotizacionId))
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
        return View(detallecotizacion);
    }

    // GET: DETALLECOTIZACIONS/Delete/5
    public async Task<IActionResult> Delete(int? detallecotizacionid)
    {
        if (detallecotizacionid == null)
        {
            return NotFound();
        }

        var detallecotizacion = await _context.DetalleCotizacions
            .FirstOrDefaultAsync(m => m.DetalleCotizacionId == detallecotizacionid);
        if (detallecotizacion == null)
        {
            return NotFound();
        }

        return View(detallecotizacion);
    }

    // POST: DETALLECOTIZACIONS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? detallecotizacionid)
    {
        var detallecotizacion = await _context.DetalleCotizacions.FindAsync(detallecotizacionid);
        if (detallecotizacion != null)
        {
            _context.DetalleCotizacions.Remove(detallecotizacion);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool DetalleCotizacionExists(int? detallecotizacionid)
    {
        return _context.DetalleCotizacions.Any(e => e.DetalleCotizacionId == detallecotizacionid);
    }
}
