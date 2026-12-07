
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class ProductoMaterialController : Controller
{
    private readonly TiendaMueblesContext _context;

    public ProductoMaterialController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: PRODUCTOMATERIALS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.ProductoMaterials.ToListAsync());
    }

    // GET: PRODUCTOMATERIALS/Details/5
    public async Task<IActionResult> Details(int? productoid)
    {
        if (productoid == null)
        {
            return NotFound();
        }

        var productomaterial = await _context.ProductoMaterials
            .FirstOrDefaultAsync(m => m.ProductoId == productoid);
        if (productomaterial == null)
        {
            return NotFound();
        }

        return View(productomaterial);
    }

    // GET: PRODUCTOMATERIALS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PRODUCTOMATERIALS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ProductoId,MaterialId,Porcentaje,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Material,Producto")] ProductoMaterial productomaterial)
    {
        if (ModelState.IsValid)
        {
            _context.Add(productomaterial);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(productomaterial);
    }

    // GET: PRODUCTOMATERIALS/Edit/5
    public async Task<IActionResult> Edit(int? productoid)
    {
        if (productoid == null)
        {
            return NotFound();
        }

        var productomaterial = await _context.ProductoMaterials.FindAsync(productoid);
        if (productomaterial == null)
        {
            return NotFound();
        }
        return View(productomaterial);
    }

    // POST: PRODUCTOMATERIALS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? productoid, [Bind("ProductoId,MaterialId,Porcentaje,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Material,Producto")] ProductoMaterial productomaterial)
    {
        if (productoid != productomaterial.ProductoId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(productomaterial);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductoMaterialExists(productomaterial.ProductoId))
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
        return View(productomaterial);
    }

    // GET: PRODUCTOMATERIALS/Delete/5
    public async Task<IActionResult> Delete(int? productoid)
    {
        if (productoid == null)
        {
            return NotFound();
        }

        var productomaterial = await _context.ProductoMaterials
            .FirstOrDefaultAsync(m => m.ProductoId == productoid);
        if (productomaterial == null)
        {
            return NotFound();
        }

        return View(productomaterial);
    }

    // POST: PRODUCTOMATERIALS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? productoid)
    {
        var productomaterial = await _context.ProductoMaterials.FindAsync(productoid);
        if (productomaterial != null)
        {
            _context.ProductoMaterials.Remove(productomaterial);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ProductoMaterialExists(int? productoid)
    {
        return _context.ProductoMaterials.Any(e => e.ProductoId == productoid);
    }
}
