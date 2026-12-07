
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class TiposMovimientoController : Controller
{
    private readonly TiendaMueblesContext _context;

    public TiposMovimientoController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: TIPOSMOVIMIENTOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.TiposMovimientos.ToListAsync());
    }

    // GET: TIPOSMOVIMIENTOS/Details/5
    public async Task<IActionResult> Details(int? tipomovimientoid)
    {
        if (tipomovimientoid == null)
        {
            return NotFound();
        }

        var tiposmovimiento = await _context.TiposMovimientos
            .FirstOrDefaultAsync(m => m.TipoMovimientoId == tipomovimientoid);
        if (tiposmovimiento == null)
        {
            return NotFound();
        }

        return View(tiposmovimiento);
    }

    // GET: TIPOSMOVIMIENTOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: TIPOSMOVIMIENTOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("TipoMovimientoId,Nombre,Descripcion,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,MovimientosInventarios")] TiposMovimiento tiposmovimiento)
    {
        if (ModelState.IsValid)
        {
            _context.Add(tiposmovimiento);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(tiposmovimiento);
    }

    // GET: TIPOSMOVIMIENTOS/Edit/5
    public async Task<IActionResult> Edit(int? tipomovimientoid)
    {
        if (tipomovimientoid == null)
        {
            return NotFound();
        }

        var tiposmovimiento = await _context.TiposMovimientos.FindAsync(tipomovimientoid);
        if (tiposmovimiento == null)
        {
            return NotFound();
        }
        return View(tiposmovimiento);
    }

    // POST: TIPOSMOVIMIENTOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? tipomovimientoid, [Bind("TipoMovimientoId,Nombre,Descripcion,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,MovimientosInventarios")] TiposMovimiento tiposmovimiento)
    {
        if (tipomovimientoid != tiposmovimiento.TipoMovimientoId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(tiposmovimiento);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TiposMovimientoExists(tiposmovimiento.TipoMovimientoId))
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
        return View(tiposmovimiento);
    }

    // GET: TIPOSMOVIMIENTOS/Delete/5
    public async Task<IActionResult> Delete(int? tipomovimientoid)
    {
        if (tipomovimientoid == null)
        {
            return NotFound();
        }

        var tiposmovimiento = await _context.TiposMovimientos
            .FirstOrDefaultAsync(m => m.TipoMovimientoId == tipomovimientoid);
        if (tiposmovimiento == null)
        {
            return NotFound();
        }

        return View(tiposmovimiento);
    }

    // POST: TIPOSMOVIMIENTOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? tipomovimientoid)
    {
        var tiposmovimiento = await _context.TiposMovimientos.FindAsync(tipomovimientoid);
        if (tiposmovimiento != null)
        {
            _context.TiposMovimientos.Remove(tiposmovimiento);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool TiposMovimientoExists(int? tipomovimientoid)
    {
        return _context.TiposMovimientos.Any(e => e.TipoMovimientoId == tipomovimientoid);
    }
}
