
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class MetodosPagoController : Controller
{
    private readonly TiendaMueblesContext _context;

    public MetodosPagoController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: METODOSPAGOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.MetodosPagos.ToListAsync());
    }

    // GET: METODOSPAGOS/Details/5
    public async Task<IActionResult> Details(int? metodopagoid)
    {
        if (metodopagoid == null)
        {
            return NotFound();
        }

        var metodospago = await _context.MetodosPagos
            .FirstOrDefaultAsync(m => m.MetodoPagoId == metodopagoid);
        if (metodospago == null)
        {
            return NotFound();
        }

        return View(metodospago);
    }

    // GET: METODOSPAGOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: METODOSPAGOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MetodoPagoId,Nombre,Descripcion,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Pagos")] MetodosPago metodospago)
    {
        if (ModelState.IsValid)
        {
            _context.Add(metodospago);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(metodospago);
    }

    // GET: METODOSPAGOS/Edit/5
    public async Task<IActionResult> Edit(int? metodopagoid)
    {
        if (metodopagoid == null)
        {
            return NotFound();
        }

        var metodospago = await _context.MetodosPagos.FindAsync(metodopagoid);
        if (metodospago == null)
        {
            return NotFound();
        }
        return View(metodospago);
    }

    // POST: METODOSPAGOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? metodopagoid, [Bind("MetodoPagoId,Nombre,Descripcion,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Pagos")] MetodosPago metodospago)
    {
        if (metodopagoid != metodospago.MetodoPagoId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(metodospago);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MetodosPagoExists(metodospago.MetodoPagoId))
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
        return View(metodospago);
    }

    // GET: METODOSPAGOS/Delete/5
    public async Task<IActionResult> Delete(int? metodopagoid)
    {
        if (metodopagoid == null)
        {
            return NotFound();
        }

        var metodospago = await _context.MetodosPagos
            .FirstOrDefaultAsync(m => m.MetodoPagoId == metodopagoid);
        if (metodospago == null)
        {
            return NotFound();
        }

        return View(metodospago);
    }

    // POST: METODOSPAGOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? metodopagoid)
    {
        var metodospago = await _context.MetodosPagos.FindAsync(metodopagoid);
        if (metodospago != null)
        {
            _context.MetodosPagos.Remove(metodospago);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool MetodosPagoExists(int? metodopagoid)
    {
        return _context.MetodosPagos.Any(e => e.MetodoPagoId == metodopagoid);
    }
}
