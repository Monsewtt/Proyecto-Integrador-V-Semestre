
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class MaterialeController : Controller
{
    private readonly TiendaMueblesContext _context;

    public MaterialeController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: MATERIALES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Materiales.ToListAsync());
    }

    // GET: MATERIALES/Details/5
    public async Task<IActionResult> Details(int? materialid)
    {
        if (materialid == null)
        {
            return NotFound();
        }

        var materiale = await _context.Materiales
            .FirstOrDefaultAsync(m => m.MaterialId == materialid);
        if (materiale == null)
        {
            return NotFound();
        }

        return View(materiale);
    }

    // GET: MATERIALES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: MATERIALES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MaterialId,Nombre,Descripcion,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,ProductoMaterials")] Materiale materiale)
    {
        if (ModelState.IsValid)
        {
            _context.Add(materiale);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(materiale);
    }

    // GET: MATERIALES/Edit/5
    public async Task<IActionResult> Edit(int? materialid)
    {
        if (materialid == null)
        {
            return NotFound();
        }

        var materiale = await _context.Materiales.FindAsync(materialid);
        if (materiale == null)
        {
            return NotFound();
        }
        return View(materiale);
    }

    // POST: MATERIALES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? materialid, [Bind("MaterialId,Nombre,Descripcion,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,ProductoMaterials")] Materiale materiale)
    {
        if (materialid != materiale.MaterialId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(materiale);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MaterialeExists(materiale.MaterialId))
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
        return View(materiale);
    }

    // GET: MATERIALES/Delete/5
    public async Task<IActionResult> Delete(int? materialid)
    {
        if (materialid == null)
        {
            return NotFound();
        }

        var materiale = await _context.Materiales
            .FirstOrDefaultAsync(m => m.MaterialId == materialid);
        if (materiale == null)
        {
            return NotFound();
        }

        return View(materiale);
    }

    // POST: MATERIALES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? materialid)
    {
        var materiale = await _context.Materiales.FindAsync(materialid);
        if (materiale != null)
        {
            _context.Materiales.Remove(materiale);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool MaterialeExists(int? materialid)
    {
        return _context.Materiales.Any(e => e.MaterialId == materialid);
    }
}
