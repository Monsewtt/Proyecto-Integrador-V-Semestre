
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class PagoController : Controller
{
    private readonly TiendaMueblesContext _context;

    public PagoController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: PAGOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Pagos.ToListAsync());
    }

    // GET: PAGOS/Details/5
    public async Task<IActionResult> Details(int? pagoid)
    {
        if (pagoid == null)
        {
            return NotFound();
        }

        var pago = await _context.Pagos
            .FirstOrDefaultAsync(m => m.PagoId == pagoid);
        if (pago == null)
        {
            return NotFound();
        }

        return View(pago);
    }

    // GET: PAGOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PAGOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("PagoId,VentaId,MetodoPagoId,FechaPago,Monto,Referencia,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,MetodoPago,Venta")] Pago pago)
    {
        if (ModelState.IsValid)
        {
            _context.Add(pago);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(pago);
    }

    // GET: PAGOS/Edit/5
    public async Task<IActionResult> Edit(int? pagoid)
    {
        if (pagoid == null)
        {
            return NotFound();
        }

        var pago = await _context.Pagos.FindAsync(pagoid);
        if (pago == null)
        {
            return NotFound();
        }
        return View(pago);
    }

    // POST: PAGOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? pagoid, [Bind("PagoId,VentaId,MetodoPagoId,FechaPago,Monto,Referencia,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,MetodoPago,Venta")] Pago pago)
    {
        if (pagoid != pago.PagoId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(pago);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PagoExists(pago.PagoId))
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
        return View(pago);
    }

    // GET: PAGOS/Delete/5
    public async Task<IActionResult> Delete(int? pagoid)
    {
        if (pagoid == null)
        {
            return NotFound();
        }

        var pago = await _context.Pagos
            .FirstOrDefaultAsync(m => m.PagoId == pagoid);
        if (pago == null)
        {
            return NotFound();
        }

        return View(pago);
    }

    // POST: PAGOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? pagoid)
    {
        var pago = await _context.Pagos.FindAsync(pagoid);
        if (pago != null)
        {
            _context.Pagos.Remove(pago);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool PagoExists(int? pagoid)
    {
        return _context.Pagos.Any(e => e.PagoId == pagoid);
    }
}
