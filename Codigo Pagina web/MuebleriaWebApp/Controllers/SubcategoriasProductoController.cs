
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class SubcategoriasProductoController : Controller
{
    private readonly TiendaMueblesContext _context;

    public SubcategoriasProductoController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: SUBCATEGORIASPRODUCTOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.SubcategoriasProductos.ToListAsync());
    }

    // GET: SUBCATEGORIASPRODUCTOS/Details/5
    public async Task<IActionResult> Details(int? subcategoriaid)
    {
        if (subcategoriaid == null)
        {
            return NotFound();
        }

        var subcategoriasproducto = await _context.SubcategoriasProductos
            .FirstOrDefaultAsync(m => m.SubcategoriaId == subcategoriaid);
        if (subcategoriasproducto == null)
        {
            return NotFound();
        }

        return View(subcategoriasproducto);
    }

    // GET: SUBCATEGORIASPRODUCTOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: SUBCATEGORIASPRODUCTOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("SubcategoriaId,CategoriaId,Nombre,Descripcion,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Categoria,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Productos")] SubcategoriasProducto subcategoriasproducto)
    {
        if (ModelState.IsValid)
        {
            _context.Add(subcategoriasproducto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(subcategoriasproducto);
    }

    // GET: SUBCATEGORIASPRODUCTOS/Edit/5
    public async Task<IActionResult> Edit(int? subcategoriaid)
    {
        if (subcategoriaid == null)
        {
            return NotFound();
        }

        var subcategoriasproducto = await _context.SubcategoriasProductos.FindAsync(subcategoriaid);
        if (subcategoriasproducto == null)
        {
            return NotFound();
        }
        return View(subcategoriasproducto);
    }

    // POST: SUBCATEGORIASPRODUCTOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? subcategoriaid, [Bind("SubcategoriaId,CategoriaId,Nombre,Descripcion,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Categoria,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Productos")] SubcategoriasProducto subcategoriasproducto)
    {
        if (subcategoriaid != subcategoriasproducto.SubcategoriaId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(subcategoriasproducto);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SubcategoriasProductoExists(subcategoriasproducto.SubcategoriaId))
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
        return View(subcategoriasproducto);
    }

    // GET: SUBCATEGORIASPRODUCTOS/Delete/5
    public async Task<IActionResult> Delete(int? subcategoriaid)
    {
        if (subcategoriaid == null)
        {
            return NotFound();
        }

        var subcategoriasproducto = await _context.SubcategoriasProductos
            .FirstOrDefaultAsync(m => m.SubcategoriaId == subcategoriaid);
        if (subcategoriasproducto == null)
        {
            return NotFound();
        }

        return View(subcategoriasproducto);
    }

    // POST: SUBCATEGORIASPRODUCTOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? subcategoriaid)
    {
        var subcategoriasproducto = await _context.SubcategoriasProductos.FindAsync(subcategoriaid);
        if (subcategoriasproducto != null)
        {
            _context.SubcategoriasProductos.Remove(subcategoriasproducto);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool SubcategoriasProductoExists(int? subcategoriaid)
    {
        return _context.SubcategoriasProductos.Any(e => e.SubcategoriaId == subcategoriaid);
    }
}
