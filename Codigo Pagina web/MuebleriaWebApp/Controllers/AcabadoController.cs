
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class AcabadoController : Controller
{
    private readonly TiendaMueblesContext _context;

    public AcabadoController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: ACABADOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Acabados.ToListAsync());
    }

    // GET: ACABADOS/Details/5
    public async Task<IActionResult> Details(int? acabadoid)
    {
        if (acabadoid == null)
        {
            return NotFound();
        }

        var acabado = await _context.Acabados
            .FirstOrDefaultAsync(m => m.AcabadoId == acabadoid);
        if (acabado == null)
        {
            return NotFound();
        }

        return View(acabado);
    }

    // GET: ACABADOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ACABADOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("AcabadoId,Nombre,Descripcion,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,VariantesProductos")] Acabado acabado)
    {
        if (ModelState.IsValid)
        {
            _context.Add(acabado);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(acabado);
    }

    // GET: ACABADOS/Edit/5
    public async Task<IActionResult> Edit(int? acabadoid)
    {
        if (acabadoid == null)
        {
            return NotFound();
        }

        var acabado = await _context.Acabados.FindAsync(acabadoid);
        if (acabado == null)
        {
            return NotFound();
        }
        return View(acabado);
    }

    // POST: ACABADOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? acabadoid, [Bind("AcabadoId,Nombre,Descripcion,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,VariantesProductos")] Acabado acabado)
    {
        if (acabadoid != acabado.AcabadoId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(acabado);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AcabadoExists(acabado.AcabadoId))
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
        return View(acabado);
    }

    // GET: ACABADOS/Delete/5
    public async Task<IActionResult> Delete(int? acabadoid)
    {
        if (acabadoid == null)
        {
            return NotFound();
        }

        var acabado = await _context.Acabados
            .FirstOrDefaultAsync(m => m.AcabadoId == acabadoid);
        if (acabado == null)
        {
            return NotFound();
        }

        return View(acabado);
    }

    // POST: ACABADOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? acabadoid)
    {
        var acabado = await _context.Acabados.FindAsync(acabadoid);
        if (acabado != null)
        {
            _context.Acabados.Remove(acabado);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool AcabadoExists(int? acabadoid)
    {
        return _context.Acabados.Any(e => e.AcabadoId == acabadoid);
    }
}
