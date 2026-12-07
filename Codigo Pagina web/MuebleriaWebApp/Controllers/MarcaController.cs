
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class MarcaController : Controller
{
    private readonly TiendaMueblesContext _context;

    public MarcaController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: MARCAS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Marcas.ToListAsync());
    }

    // GET: MARCAS/Details/5
    public async Task<IActionResult> Details(int? marcaid)
    {
        if (marcaid == null)
        {
            return NotFound();
        }

        var marca = await _context.Marcas
            .FirstOrDefaultAsync(m => m.MarcaId == marcaid);
        if (marca == null)
        {
            return NotFound();
        }

        return View(marca);
    }

    // GET: MARCAS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: MARCAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MarcaId,Nombre,Descripcion,PaisOrigen,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Modelos,Productos")] Marca marca)
    {
        if (ModelState.IsValid)
        {
            _context.Add(marca);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(marca);
    }

    // GET: MARCAS/Edit/5
    public async Task<IActionResult> Edit(int? marcaid)
    {
        if (marcaid == null)
        {
            return NotFound();
        }

        var marca = await _context.Marcas.FindAsync(marcaid);
        if (marca == null)
        {
            return NotFound();
        }
        return View(marca);
    }

    // POST: MARCAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? marcaid, [Bind("MarcaId,Nombre,Descripcion,PaisOrigen,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Modelos,Productos")] Marca marca)
    {
        if (marcaid != marca.MarcaId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(marca);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MarcaExists(marca.MarcaId))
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
        return View(marca);
    }

    // GET: MARCAS/Delete/5
    public async Task<IActionResult> Delete(int? marcaid)
    {
        if (marcaid == null)
        {
            return NotFound();
        }

        var marca = await _context.Marcas
            .FirstOrDefaultAsync(m => m.MarcaId == marcaid);
        if (marca == null)
        {
            return NotFound();
        }

        return View(marca);
    }

    // POST: MARCAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? marcaid)
    {
        var marca = await _context.Marcas.FindAsync(marcaid);
        if (marca != null)
        {
            _context.Marcas.Remove(marca);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool MarcaExists(int? marcaid)
    {
        return _context.Marcas.Any(e => e.MarcaId == marcaid);
    }
}
