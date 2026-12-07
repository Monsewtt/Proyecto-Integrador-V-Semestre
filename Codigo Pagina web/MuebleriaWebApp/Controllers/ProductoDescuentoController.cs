
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class ProductoDescuentoController : Controller
{
    private readonly TiendaMueblesContext _context;

    public ProductoDescuentoController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: PRODUCTODESCUENTOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.ProductoDescuentos.ToListAsync());
    }

    // GET: PRODUCTODESCUENTOS/Details/5
    public async Task<IActionResult> Details(int? productoid)
    {
        if (productoid == null)
        {
            return NotFound();
        }

        var productodescuento = await _context.ProductoDescuentos
            .FirstOrDefaultAsync(m => m.ProductoId == productoid);
        if (productodescuento == null)
        {
            return NotFound();
        }

        return View(productodescuento);
    }

    // GET: PRODUCTODESCUENTOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PRODUCTODESCUENTOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ProductoId,DescuentoId,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Descuento,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Producto")] ProductoDescuento productodescuento)
    {
        if (ModelState.IsValid)
        {
            _context.Add(productodescuento);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(productodescuento);
    }

    // GET: PRODUCTODESCUENTOS/Edit/5
    public async Task<IActionResult> Edit(int? productoid)
    {
        if (productoid == null)
        {
            return NotFound();
        }

        var productodescuento = await _context.ProductoDescuentos.FindAsync(productoid);
        if (productodescuento == null)
        {
            return NotFound();
        }
        return View(productodescuento);
    }

    // POST: PRODUCTODESCUENTOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? productoid, [Bind("ProductoId,DescuentoId,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Descuento,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Producto")] ProductoDescuento productodescuento)
    {
        if (productoid != productodescuento.ProductoId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(productodescuento);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductoDescuentoExists(productodescuento.ProductoId))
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
        return View(productodescuento);
    }

    // GET: PRODUCTODESCUENTOS/Delete/5
    public async Task<IActionResult> Delete(int? productoid)
    {
        if (productoid == null)
        {
            return NotFound();
        }

        var productodescuento = await _context.ProductoDescuentos
            .FirstOrDefaultAsync(m => m.ProductoId == productoid);
        if (productodescuento == null)
        {
            return NotFound();
        }

        return View(productodescuento);
    }

    // POST: PRODUCTODESCUENTOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? productoid)
    {
        var productodescuento = await _context.ProductoDescuentos.FindAsync(productoid);
        if (productodescuento != null)
        {
            _context.ProductoDescuentos.Remove(productodescuento);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ProductoDescuentoExists(int? productoid)
    {
        return _context.ProductoDescuentos.Any(e => e.ProductoId == productoid);
    }
}
