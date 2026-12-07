
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class ColoreController : Controller
{
    private readonly TiendaMueblesContext _context;

    public ColoreController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: COLORES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Colores.ToListAsync());
    }

    // GET: COLORES/Details/5
    public async Task<IActionResult> Details(int? colorid)
    {
        if (colorid == null)
        {
            return NotFound();
        }

        var colore = await _context.Colores
            .FirstOrDefaultAsync(m => m.ColorId == colorid);
        if (colore == null)
        {
            return NotFound();
        }

        return View(colore);
    }

    // GET: COLORES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: COLORES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ColorId,Nombre,CodigoHex,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,VariantesProductos")] Colore colore)
    {
        if (ModelState.IsValid)
        {
            _context.Add(colore);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(colore);
    }

    // GET: COLORES/Edit/5
    public async Task<IActionResult> Edit(int? colorid)
    {
        if (colorid == null)
        {
            return NotFound();
        }

        var colore = await _context.Colores.FindAsync(colorid);
        if (colore == null)
        {
            return NotFound();
        }
        return View(colore);
    }

    // POST: COLORES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? colorid, [Bind("ColorId,Nombre,CodigoHex,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,VariantesProductos")] Colore colore)
    {
        if (colorid != colore.ColorId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(colore);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ColoreExists(colore.ColorId))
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
        return View(colore);
    }

    // GET: COLORES/Delete/5
    public async Task<IActionResult> Delete(int? colorid)
    {
        if (colorid == null)
        {
            return NotFound();
        }

        var colore = await _context.Colores
            .FirstOrDefaultAsync(m => m.ColorId == colorid);
        if (colore == null)
        {
            return NotFound();
        }

        return View(colore);
    }

    // POST: COLORES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? colorid)
    {
        var colore = await _context.Colores.FindAsync(colorid);
        if (colore != null)
        {
            _context.Colores.Remove(colore);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ColoreExists(int? colorid)
    {
        return _context.Colores.Any(e => e.ColorId == colorid);
    }
}
