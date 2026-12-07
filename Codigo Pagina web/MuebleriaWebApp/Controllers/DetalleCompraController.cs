
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class DetalleCompraController : Controller
{
    private readonly TiendaMueblesContext _context;

    public DetalleCompraController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: DETALLECOMPRAS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.DetalleCompras.ToListAsync());
    }

    // GET: DETALLECOMPRAS/Details/5
    public async Task<IActionResult> Details(int? detallecompraid)
    {
        if (detallecompraid == null)
        {
            return NotFound();
        }

        var detallecompra = await _context.DetalleCompras
            .FirstOrDefaultAsync(m => m.DetalleCompraId == detallecompraid);
        if (detallecompra == null)
        {
            return NotFound();
        }

        return View(detallecompra);
    }

    // GET: DETALLECOMPRAS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: DETALLECOMPRAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("DetalleCompraId,CompraId,VarianteId,Cantidad,PrecioUnitario,Subtotal,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Compra,DetalleRecepcions,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Variante")] DetalleCompra detallecompra)
    {
        if (ModelState.IsValid)
        {
            _context.Add(detallecompra);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(detallecompra);
    }

    // GET: DETALLECOMPRAS/Edit/5
    public async Task<IActionResult> Edit(int? detallecompraid)
    {
        if (detallecompraid == null)
        {
            return NotFound();
        }

        var detallecompra = await _context.DetalleCompras.FindAsync(detallecompraid);
        if (detallecompra == null)
        {
            return NotFound();
        }
        return View(detallecompra);
    }

    // POST: DETALLECOMPRAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? detallecompraid, [Bind("DetalleCompraId,CompraId,VarianteId,Cantidad,PrecioUnitario,Subtotal,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Compra,DetalleRecepcions,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Variante")] DetalleCompra detallecompra)
    {
        if (detallecompraid != detallecompra.DetalleCompraId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(detallecompra);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DetalleCompraExists(detallecompra.DetalleCompraId))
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
        return View(detallecompra);
    }

    // GET: DETALLECOMPRAS/Delete/5
    public async Task<IActionResult> Delete(int? detallecompraid)
    {
        if (detallecompraid == null)
        {
            return NotFound();
        }

        var detallecompra = await _context.DetalleCompras
            .FirstOrDefaultAsync(m => m.DetalleCompraId == detallecompraid);
        if (detallecompra == null)
        {
            return NotFound();
        }

        return View(detallecompra);
    }

    // POST: DETALLECOMPRAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? detallecompraid)
    {
        var detallecompra = await _context.DetalleCompras.FindAsync(detallecompraid);
        if (detallecompra != null)
        {
            _context.DetalleCompras.Remove(detallecompra);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool DetalleCompraExists(int? detallecompraid)
    {
        return _context.DetalleCompras.Any(e => e.DetalleCompraId == detallecompraid);
    }
}
