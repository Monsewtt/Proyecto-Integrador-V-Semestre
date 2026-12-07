
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class CategoriasProductoController : Controller
{
    private readonly TiendaMueblesContext _context;

    public CategoriasProductoController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: CATEGORIASPRODUCTOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.CategoriasProductos.ToListAsync());
    }

    // GET: CATEGORIASPRODUCTOS/Details/5
    public async Task<IActionResult> Details(int? categoriaid)
    {
        if (categoriaid == null)
        {
            return NotFound();
        }

        var categoriasproducto = await _context.CategoriasProductos
            .FirstOrDefaultAsync(m => m.CategoriaId == categoriaid);
        if (categoriasproducto == null)
        {
            return NotFound();
        }

        return View(categoriasproducto);
    }

    // GET: CATEGORIASPRODUCTOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CATEGORIASPRODUCTOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CategoriaId,Nombre,Descripcion,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Productos,SubcategoriasProductos")] CategoriasProducto categoriasproducto)
    {
        if (ModelState.IsValid)
        {
            _context.Add(categoriasproducto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(categoriasproducto);
    }

    // GET: CATEGORIASPRODUCTOS/Edit/5
    public async Task<IActionResult> Edit(int? categoriaid)
    {
        if (categoriaid == null)
        {
            return NotFound();
        }

        var categoriasproducto = await _context.CategoriasProductos.FindAsync(categoriaid);
        if (categoriasproducto == null)
        {
            return NotFound();
        }
        return View(categoriasproducto);
    }

    // POST: CATEGORIASPRODUCTOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? categoriaid, [Bind("CategoriaId,Nombre,Descripcion,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Productos,SubcategoriasProductos")] CategoriasProducto categoriasproducto)
    {
        if (categoriaid != categoriasproducto.CategoriaId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(categoriasproducto);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CategoriasProductoExists(categoriasproducto.CategoriaId))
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
        return View(categoriasproducto);
    }

    // GET: CATEGORIASPRODUCTOS/Delete/5
    public async Task<IActionResult> Delete(int? categoriaid)
    {
        if (categoriaid == null)
        {
            return NotFound();
        }

        var categoriasproducto = await _context.CategoriasProductos
            .FirstOrDefaultAsync(m => m.CategoriaId == categoriaid);
        if (categoriasproducto == null)
        {
            return NotFound();
        }

        return View(categoriasproducto);
    }

    // POST: CATEGORIASPRODUCTOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? categoriaid)
    {
        var categoriasproducto = await _context.CategoriasProductos.FindAsync(categoriaid);
        if (categoriasproducto != null)
        {
            _context.CategoriasProductos.Remove(categoriasproducto);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CategoriasProductoExists(int? categoriaid)
    {
        return _context.CategoriasProductos.Any(e => e.CategoriaId == categoriaid);
    }
}
