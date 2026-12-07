
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class UbicacionesAlmacenController : Controller
{
    private readonly TiendaMueblesContext _context;

    public UbicacionesAlmacenController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: UBICACIONESALMACENS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.UbicacionesAlmacens.ToListAsync());
    }

    // GET: UBICACIONESALMACENS/Details/5
    public async Task<IActionResult> Details(int? ubicacionid)
    {
        if (ubicacionid == null)
        {
            return NotFound();
        }

        var ubicacionesalmacen = await _context.UbicacionesAlmacens
            .FirstOrDefaultAsync(m => m.UbicacionId == ubicacionid);
        if (ubicacionesalmacen == null)
        {
            return NotFound();
        }

        return View(ubicacionesalmacen);
    }

    // GET: UBICACIONESALMACENS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: UBICACIONESALMACENS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("UbicacionId,AlmacenId,Codigo,Zona,Pasillo,Estante,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Almacen,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Inventarios")] UbicacionesAlmacen ubicacionesalmacen)
    {
        if (ModelState.IsValid)
        {
            _context.Add(ubicacionesalmacen);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(ubicacionesalmacen);
    }

    // GET: UBICACIONESALMACENS/Edit/5
    public async Task<IActionResult> Edit(int? ubicacionid)
    {
        if (ubicacionid == null)
        {
            return NotFound();
        }

        var ubicacionesalmacen = await _context.UbicacionesAlmacens.FindAsync(ubicacionid);
        if (ubicacionesalmacen == null)
        {
            return NotFound();
        }
        return View(ubicacionesalmacen);
    }

    // POST: UBICACIONESALMACENS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? ubicacionid, [Bind("UbicacionId,AlmacenId,Codigo,Zona,Pasillo,Estante,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Almacen,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Inventarios")] UbicacionesAlmacen ubicacionesalmacen)
    {
        if (ubicacionid != ubicacionesalmacen.UbicacionId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(ubicacionesalmacen);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UbicacionesAlmacenExists(ubicacionesalmacen.UbicacionId))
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
        return View(ubicacionesalmacen);
    }

    // GET: UBICACIONESALMACENS/Delete/5
    public async Task<IActionResult> Delete(int? ubicacionid)
    {
        if (ubicacionid == null)
        {
            return NotFound();
        }

        var ubicacionesalmacen = await _context.UbicacionesAlmacens
            .FirstOrDefaultAsync(m => m.UbicacionId == ubicacionid);
        if (ubicacionesalmacen == null)
        {
            return NotFound();
        }

        return View(ubicacionesalmacen);
    }

    // POST: UBICACIONESALMACENS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? ubicacionid)
    {
        var ubicacionesalmacen = await _context.UbicacionesAlmacens.FindAsync(ubicacionid);
        if (ubicacionesalmacen != null)
        {
            _context.UbicacionesAlmacens.Remove(ubicacionesalmacen);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool UbicacionesAlmacenExists(int? ubicacionid)
    {
        return _context.UbicacionesAlmacens.Any(e => e.UbicacionId == ubicacionid);
    }
}
