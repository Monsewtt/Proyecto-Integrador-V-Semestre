
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class FacturaController : Controller
{
    private readonly TiendaMueblesContext _context;

    public FacturaController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: FACTURAS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Facturas.ToListAsync());
    }

    // GET: FACTURAS/Details/5
    public async Task<IActionResult> Details(int? facturaid)
    {
        if (facturaid == null)
        {
            return NotFound();
        }

        var factura = await _context.Facturas
            .FirstOrDefaultAsync(m => m.FacturaId == facturaid);
        if (factura == null)
        {
            return NotFound();
        }

        return View(factura);
    }

    // GET: FACTURAS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: FACTURAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FacturaId,VentaId,Folio,FechaEmision,Subtotal,Impuesto,Total,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Venta")] Factura factura)
    {
        if (ModelState.IsValid)
        {
            _context.Add(factura);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(factura);
    }

    // GET: FACTURAS/Edit/5
    public async Task<IActionResult> Edit(int? facturaid)
    {
        if (facturaid == null)
        {
            return NotFound();
        }

        var factura = await _context.Facturas.FindAsync(facturaid);
        if (factura == null)
        {
            return NotFound();
        }
        return View(factura);
    }

    // POST: FACTURAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? facturaid, [Bind("FacturaId,VentaId,Folio,FechaEmision,Subtotal,Impuesto,Total,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Venta")] Factura factura)
    {
        if (facturaid != factura.FacturaId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(factura);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FacturaExists(factura.FacturaId))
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
        return View(factura);
    }

    // GET: FACTURAS/Delete/5
    public async Task<IActionResult> Delete(int? facturaid)
    {
        if (facturaid == null)
        {
            return NotFound();
        }

        var factura = await _context.Facturas
            .FirstOrDefaultAsync(m => m.FacturaId == facturaid);
        if (factura == null)
        {
            return NotFound();
        }

        return View(factura);
    }

    // POST: FACTURAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? facturaid)
    {
        var factura = await _context.Facturas.FindAsync(facturaid);
        if (factura != null)
        {
            _context.Facturas.Remove(factura);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool FacturaExists(int? facturaid)
    {
        return _context.Facturas.Any(e => e.FacturaId == facturaid);
    }
}
