
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class CuentasPorCobrarController : Controller
{
    private readonly TiendaMueblesContext _context;

    public CuentasPorCobrarController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: CUENTASPORCOBRARS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.CuentasPorCobrars.ToListAsync());
    }

    // GET: CUENTASPORCOBRARS/Details/5
    public async Task<IActionResult> Details(int? cuentaid)
    {
        if (cuentaid == null)
        {
            return NotFound();
        }

        var cuentasporcobrar = await _context.CuentasPorCobrars
            .FirstOrDefaultAsync(m => m.CuentaId == cuentaid);
        if (cuentasporcobrar == null)
        {
            return NotFound();
        }

        return View(cuentasporcobrar);
    }

    // GET: CUENTASPORCOBRARS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CUENTASPORCOBRARS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CuentaId,VentaId,FechaVencimiento,MontoTotal,MontoPagado,SaldoPendiente,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Venta")] CuentasPorCobrar cuentasporcobrar)
    {
        if (ModelState.IsValid)
        {
            _context.Add(cuentasporcobrar);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(cuentasporcobrar);
    }

    // GET: CUENTASPORCOBRARS/Edit/5
    public async Task<IActionResult> Edit(int? cuentaid)
    {
        if (cuentaid == null)
        {
            return NotFound();
        }

        var cuentasporcobrar = await _context.CuentasPorCobrars.FindAsync(cuentaid);
        if (cuentasporcobrar == null)
        {
            return NotFound();
        }
        return View(cuentasporcobrar);
    }

    // POST: CUENTASPORCOBRARS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? cuentaid, [Bind("CuentaId,VentaId,FechaVencimiento,MontoTotal,MontoPagado,SaldoPendiente,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Venta")] CuentasPorCobrar cuentasporcobrar)
    {
        if (cuentaid != cuentasporcobrar.CuentaId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(cuentasporcobrar);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CuentasPorCobrarExists(cuentasporcobrar.CuentaId))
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
        return View(cuentasporcobrar);
    }

    // GET: CUENTASPORCOBRARS/Delete/5
    public async Task<IActionResult> Delete(int? cuentaid)
    {
        if (cuentaid == null)
        {
            return NotFound();
        }

        var cuentasporcobrar = await _context.CuentasPorCobrars
            .FirstOrDefaultAsync(m => m.CuentaId == cuentaid);
        if (cuentasporcobrar == null)
        {
            return NotFound();
        }

        return View(cuentasporcobrar);
    }

    // POST: CUENTASPORCOBRARS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? cuentaid)
    {
        var cuentasporcobrar = await _context.CuentasPorCobrars.FindAsync(cuentaid);
        if (cuentasporcobrar != null)
        {
            _context.CuentasPorCobrars.Remove(cuentasporcobrar);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CuentasPorCobrarExists(int? cuentaid)
    {
        return _context.CuentasPorCobrars.Any(e => e.CuentaId == cuentaid);
    }
}
