
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class DetalleDevolucionController : Controller
{
    private readonly TiendaMueblesContext _context;

    public DetalleDevolucionController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: DETALLEDEVOLUCIONS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.DetalleDevolucions.ToListAsync());
    }

    // GET: DETALLEDEVOLUCIONS/Details/5
    public async Task<IActionResult> Details(int? detalledevolucionid)
    {
        if (detalledevolucionid == null)
        {
            return NotFound();
        }

        var detalledevolucion = await _context.DetalleDevolucions
            .FirstOrDefaultAsync(m => m.DetalleDevolucionId == detalledevolucionid);
        if (detalledevolucion == null)
        {
            return NotFound();
        }

        return View(detalledevolucion);
    }

    // GET: DETALLEDEVOLUCIONS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: DETALLEDEVOLUCIONS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("DetalleDevolucionId,DevolucionId,DetalleVentaId,Cantidad,Motivo,CondicionProducto,Reembolso,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,DetalleVenta,Devolucion,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation")] DetalleDevolucion detalledevolucion)
    {
        if (ModelState.IsValid)
        {
            _context.Add(detalledevolucion);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(detalledevolucion);
    }

    // GET: DETALLEDEVOLUCIONS/Edit/5
    public async Task<IActionResult> Edit(int? detalledevolucionid)
    {
        if (detalledevolucionid == null)
        {
            return NotFound();
        }

        var detalledevolucion = await _context.DetalleDevolucions.FindAsync(detalledevolucionid);
        if (detalledevolucion == null)
        {
            return NotFound();
        }
        return View(detalledevolucion);
    }

    // POST: DETALLEDEVOLUCIONS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? detalledevolucionid, [Bind("DetalleDevolucionId,DevolucionId,DetalleVentaId,Cantidad,Motivo,CondicionProducto,Reembolso,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,DetalleVenta,Devolucion,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation")] DetalleDevolucion detalledevolucion)
    {
        if (detalledevolucionid != detalledevolucion.DetalleDevolucionId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(detalledevolucion);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DetalleDevolucionExists(detalledevolucion.DetalleDevolucionId))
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
        return View(detalledevolucion);
    }

    // GET: DETALLEDEVOLUCIONS/Delete/5
    public async Task<IActionResult> Delete(int? detalledevolucionid)
    {
        if (detalledevolucionid == null)
        {
            return NotFound();
        }

        var detalledevolucion = await _context.DetalleDevolucions
            .FirstOrDefaultAsync(m => m.DetalleDevolucionId == detalledevolucionid);
        if (detalledevolucion == null)
        {
            return NotFound();
        }

        return View(detalledevolucion);
    }

    // POST: DETALLEDEVOLUCIONS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? detalledevolucionid)
    {
        var detalledevolucion = await _context.DetalleDevolucions.FindAsync(detalledevolucionid);
        if (detalledevolucion != null)
        {
            _context.DetalleDevolucions.Remove(detalledevolucion);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool DetalleDevolucionExists(int? detalledevolucionid)
    {
        return _context.DetalleDevolucions.Any(e => e.DetalleDevolucionId == detalledevolucionid);
    }
}
