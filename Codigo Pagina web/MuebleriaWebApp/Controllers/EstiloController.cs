
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class EstiloController : Controller
{
    private readonly TiendaMueblesContext _context;

    public EstiloController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: ESTILOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Estilos.ToListAsync());
    }

    // GET: ESTILOS/Details/5
    public async Task<IActionResult> Details(int? estiloid)
    {
        if (estiloid == null)
        {
            return NotFound();
        }

        var estilo = await _context.Estilos
            .FirstOrDefaultAsync(m => m.EstiloId == estiloid);
        if (estilo == null)
        {
            return NotFound();
        }

        return View(estilo);
    }

    // GET: ESTILOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ESTILOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("EstiloId,Nombre,Descripcion,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,VariantesProductos")] Estilo estilo)
    {
        if (ModelState.IsValid)
        {
            _context.Add(estilo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(estilo);
    }

    // GET: ESTILOS/Edit/5
    public async Task<IActionResult> Edit(int? estiloid)
    {
        if (estiloid == null)
        {
            return NotFound();
        }

        var estilo = await _context.Estilos.FindAsync(estiloid);
        if (estilo == null)
        {
            return NotFound();
        }
        return View(estilo);
    }

    // POST: ESTILOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? estiloid, [Bind("EstiloId,Nombre,Descripcion,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,VariantesProductos")] Estilo estilo)
    {
        if (estiloid != estilo.EstiloId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(estilo);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EstiloExists(estilo.EstiloId))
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
        return View(estilo);
    }

    // GET: ESTILOS/Delete/5
    public async Task<IActionResult> Delete(int? estiloid)
    {
        if (estiloid == null)
        {
            return NotFound();
        }

        var estilo = await _context.Estilos
            .FirstOrDefaultAsync(m => m.EstiloId == estiloid);
        if (estilo == null)
        {
            return NotFound();
        }

        return View(estilo);
    }

    // POST: ESTILOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? estiloid)
    {
        var estilo = await _context.Estilos.FindAsync(estiloid);
        if (estilo != null)
        {
            _context.Estilos.Remove(estilo);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool EstiloExists(int? estiloid)
    {
        return _context.Estilos.Any(e => e.EstiloId == estiloid);
    }
}
