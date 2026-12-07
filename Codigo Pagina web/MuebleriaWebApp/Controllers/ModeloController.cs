
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class ModeloController : Controller
{
    private readonly TiendaMueblesContext _context;

    public ModeloController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: MODELOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Modelos.ToListAsync());
    }

    // GET: MODELOS/Details/5
    public async Task<IActionResult> Details(int? modeloid)
    {
        if (modeloid == null)
        {
            return NotFound();
        }

        var modelo = await _context.Modelos
            .FirstOrDefaultAsync(m => m.ModeloId == modeloid);
        if (modelo == null)
        {
            return NotFound();
        }

        return View(modelo);
    }

    // GET: MODELOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: MODELOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ModeloId,MarcaId,Nombre,Descripcion,AnioModelo,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Marca,Productos")] Modelo modelo)
    {
        if (ModelState.IsValid)
        {
            _context.Add(modelo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(modelo);
    }

    // GET: MODELOS/Edit/5
    public async Task<IActionResult> Edit(int? modeloid)
    {
        if (modeloid == null)
        {
            return NotFound();
        }

        var modelo = await _context.Modelos.FindAsync(modeloid);
        if (modelo == null)
        {
            return NotFound();
        }
        return View(modelo);
    }

    // POST: MODELOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? modeloid, [Bind("ModeloId,MarcaId,Nombre,Descripcion,AnioModelo,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Marca,Productos")] Modelo modelo)
    {
        if (modeloid != modelo.ModeloId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(modelo);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ModeloExists(modelo.ModeloId))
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
        return View(modelo);
    }

    // GET: MODELOS/Delete/5
    public async Task<IActionResult> Delete(int? modeloid)
    {
        if (modeloid == null)
        {
            return NotFound();
        }

        var modelo = await _context.Modelos
            .FirstOrDefaultAsync(m => m.ModeloId == modeloid);
        if (modelo == null)
        {
            return NotFound();
        }

        return View(modelo);
    }

    // POST: MODELOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? modeloid)
    {
        var modelo = await _context.Modelos.FindAsync(modeloid);
        if (modelo != null)
        {
            _context.Modelos.Remove(modelo);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ModeloExists(int? modeloid)
    {
        return _context.Modelos.Any(e => e.ModeloId == modeloid);
    }
}
