
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class ImpuestoController : Controller
{
    private readonly TiendaMueblesContext _context;

    public ImpuestoController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: IMPUESTOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Impuestos.ToListAsync());
    }

    // GET: IMPUESTOS/Details/5
    public async Task<IActionResult> Details(int? impuestoid)
    {
        if (impuestoid == null)
        {
            return NotFound();
        }

        var impuesto = await _context.Impuestos
            .FirstOrDefaultAsync(m => m.ImpuestoId == impuestoid);
        if (impuesto == null)
        {
            return NotFound();
        }

        return View(impuesto);
    }

    // GET: IMPUESTOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: IMPUESTOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ImpuestoId,Nombre,Tasa,Descripcion,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,DetalleVenta,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation")] Impuesto impuesto)
    {
        if (ModelState.IsValid)
        {
            _context.Add(impuesto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(impuesto);
    }

    // GET: IMPUESTOS/Edit/5
    public async Task<IActionResult> Edit(int? impuestoid)
    {
        if (impuestoid == null)
        {
            return NotFound();
        }

        var impuesto = await _context.Impuestos.FindAsync(impuestoid);
        if (impuesto == null)
        {
            return NotFound();
        }
        return View(impuesto);
    }

    // POST: IMPUESTOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? impuestoid, [Bind("ImpuestoId,Nombre,Tasa,Descripcion,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,DetalleVenta,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation")] Impuesto impuesto)
    {
        if (impuestoid != impuesto.ImpuestoId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(impuesto);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ImpuestoExists(impuesto.ImpuestoId))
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
        return View(impuesto);
    }

    // GET: IMPUESTOS/Delete/5
    public async Task<IActionResult> Delete(int? impuestoid)
    {
        if (impuestoid == null)
        {
            return NotFound();
        }

        var impuesto = await _context.Impuestos
            .FirstOrDefaultAsync(m => m.ImpuestoId == impuestoid);
        if (impuesto == null)
        {
            return NotFound();
        }

        return View(impuesto);
    }

    // POST: IMPUESTOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? impuestoid)
    {
        var impuesto = await _context.Impuestos.FindAsync(impuestoid);
        if (impuesto != null)
        {
            _context.Impuestos.Remove(impuesto);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ImpuestoExists(int? impuestoid)
    {
        return _context.Impuestos.Any(e => e.ImpuestoId == impuestoid);
    }
}
