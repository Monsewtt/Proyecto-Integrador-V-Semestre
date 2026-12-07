
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class CotizacioneController : Controller
{
    private readonly TiendaMueblesContext _context;

    public CotizacioneController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: COTIZACIONES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Cotizaciones.ToListAsync());
    }

    // GET: COTIZACIONES/Details/5
    public async Task<IActionResult> Details(int? cotizacionid)
    {
        if (cotizacionid == null)
        {
            return NotFound();
        }

        var cotizacione = await _context.Cotizaciones
            .FirstOrDefaultAsync(m => m.CotizacionId == cotizacionid);
        if (cotizacione == null)
        {
            return NotFound();
        }

        return View(cotizacione);
    }

    // GET: COTIZACIONES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: COTIZACIONES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CotizacionId,ClienteId,EmpleadoId,FechaCotizacion,FechaVencimiento,Total,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Cliente,DetalleCotizacions,Empleado,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation")] Cotizacione cotizacione)
    {
        if (ModelState.IsValid)
        {
            _context.Add(cotizacione);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(cotizacione);
    }

    // GET: COTIZACIONES/Edit/5
    public async Task<IActionResult> Edit(int? cotizacionid)
    {
        if (cotizacionid == null)
        {
            return NotFound();
        }

        var cotizacione = await _context.Cotizaciones.FindAsync(cotizacionid);
        if (cotizacione == null)
        {
            return NotFound();
        }
        return View(cotizacione);
    }

    // POST: COTIZACIONES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? cotizacionid, [Bind("CotizacionId,ClienteId,EmpleadoId,FechaCotizacion,FechaVencimiento,Total,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Cliente,DetalleCotizacions,Empleado,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation")] Cotizacione cotizacione)
    {
        if (cotizacionid != cotizacione.CotizacionId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(cotizacione);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CotizacioneExists(cotizacione.CotizacionId))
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
        return View(cotizacione);
    }

    // GET: COTIZACIONES/Delete/5
    public async Task<IActionResult> Delete(int? cotizacionid)
    {
        if (cotizacionid == null)
        {
            return NotFound();
        }

        var cotizacione = await _context.Cotizaciones
            .FirstOrDefaultAsync(m => m.CotizacionId == cotizacionid);
        if (cotizacione == null)
        {
            return NotFound();
        }

        return View(cotizacione);
    }

    // POST: COTIZACIONES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? cotizacionid)
    {
        var cotizacione = await _context.Cotizaciones.FindAsync(cotizacionid);
        if (cotizacione != null)
        {
            _context.Cotizaciones.Remove(cotizacione);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CotizacioneExists(int? cotizacionid)
    {
        return _context.Cotizaciones.Any(e => e.CotizacionId == cotizacionid);
    }
}
