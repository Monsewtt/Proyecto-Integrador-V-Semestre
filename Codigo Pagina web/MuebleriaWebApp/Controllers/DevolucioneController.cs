
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class DevolucioneController : Controller
{
    private readonly TiendaMueblesContext _context;

    public DevolucioneController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: DEVOLUCIONES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Devoluciones.ToListAsync());
    }

    // GET: DEVOLUCIONES/Details/5
    public async Task<IActionResult> Details(int? devolucionid)
    {
        if (devolucionid == null)
        {
            return NotFound();
        }

        var devolucione = await _context.Devoluciones
            .FirstOrDefaultAsync(m => m.DevolucionId == devolucionid);
        if (devolucione == null)
        {
            return NotFound();
        }

        return View(devolucione);
    }

    // GET: DEVOLUCIONES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: DEVOLUCIONES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("DevolucionId,VentaId,EmpleadoId,FechaDevolucion,Motivo,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,DetalleDevolucions,Empleado,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Venta")] Devolucione devolucione)
    {
        if (ModelState.IsValid)
        {
            _context.Add(devolucione);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(devolucione);
    }

    // GET: DEVOLUCIONES/Edit/5
    public async Task<IActionResult> Edit(int? devolucionid)
    {
        if (devolucionid == null)
        {
            return NotFound();
        }

        var devolucione = await _context.Devoluciones.FindAsync(devolucionid);
        if (devolucione == null)
        {
            return NotFound();
        }
        return View(devolucione);
    }

    // POST: DEVOLUCIONES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? devolucionid, [Bind("DevolucionId,VentaId,EmpleadoId,FechaDevolucion,Motivo,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,DetalleDevolucions,Empleado,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Venta")] Devolucione devolucione)
    {
        if (devolucionid != devolucione.DevolucionId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(devolucione);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DevolucioneExists(devolucione.DevolucionId))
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
        return View(devolucione);
    }

    // GET: DEVOLUCIONES/Delete/5
    public async Task<IActionResult> Delete(int? devolucionid)
    {
        if (devolucionid == null)
        {
            return NotFound();
        }

        var devolucione = await _context.Devoluciones
            .FirstOrDefaultAsync(m => m.DevolucionId == devolucionid);
        if (devolucione == null)
        {
            return NotFound();
        }

        return View(devolucione);
    }

    // POST: DEVOLUCIONES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? devolucionid)
    {
        var devolucione = await _context.Devoluciones.FindAsync(devolucionid);
        if (devolucione != null)
        {
            _context.Devoluciones.Remove(devolucione);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool DevolucioneExists(int? devolucionid)
    {
        return _context.Devoluciones.Any(e => e.DevolucionId == devolucionid);
    }
}
