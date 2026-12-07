
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class PuestoController : Controller
{
    private readonly TiendaMueblesContext _context;

    public PuestoController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: PUESTOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Puestos.ToListAsync());
    }

    // GET: PUESTOS/Details/5
    public async Task<IActionResult> Details(int? puestoid)
    {
        if (puestoid == null)
        {
            return NotFound();
        }

        var puesto = await _context.Puestos
            .FirstOrDefaultAsync(m => m.PuestoId == puestoid);
        if (puesto == null)
        {
            return NotFound();
        }

        return View(puesto);
    }

    // GET: PUESTOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PUESTOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("PuestoId,Nombre,Descripcion,SalarioBase,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Empleados,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation")] Puesto puesto)
    {
        if (ModelState.IsValid)
        {
            _context.Add(puesto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(puesto);
    }

    // GET: PUESTOS/Edit/5
    public async Task<IActionResult> Edit(int? puestoid)
    {
        if (puestoid == null)
        {
            return NotFound();
        }

        var puesto = await _context.Puestos.FindAsync(puestoid);
        if (puesto == null)
        {
            return NotFound();
        }
        return View(puesto);
    }

    // POST: PUESTOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? puestoid, [Bind("PuestoId,Nombre,Descripcion,SalarioBase,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Empleados,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation")] Puesto puesto)
    {
        if (puestoid != puesto.PuestoId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(puesto);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PuestoExists(puesto.PuestoId))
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
        return View(puesto);
    }

    // GET: PUESTOS/Delete/5
    public async Task<IActionResult> Delete(int? puestoid)
    {
        if (puestoid == null)
        {
            return NotFound();
        }

        var puesto = await _context.Puestos
            .FirstOrDefaultAsync(m => m.PuestoId == puestoid);
        if (puesto == null)
        {
            return NotFound();
        }

        return View(puesto);
    }

    // POST: PUESTOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? puestoid)
    {
        var puesto = await _context.Puestos.FindAsync(puestoid);
        if (puesto != null)
        {
            _context.Puestos.Remove(puesto);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool PuestoExists(int? puestoid)
    {
        return _context.Puestos.Any(e => e.PuestoId == puestoid);
    }
}
