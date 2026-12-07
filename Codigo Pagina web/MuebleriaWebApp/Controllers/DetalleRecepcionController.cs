
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class DetalleRecepcionController : Controller
{
    private readonly TiendaMueblesContext _context;

    public DetalleRecepcionController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: DETALLERECEPCIONS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.DetalleRecepcions.ToListAsync());
    }

    // GET: DETALLERECEPCIONS/Details/5
    public async Task<IActionResult> Details(int? detallerecepcionid)
    {
        if (detallerecepcionid == null)
        {
            return NotFound();
        }

        var detallerecepcion = await _context.DetalleRecepcions
            .FirstOrDefaultAsync(m => m.DetalleRecepcionId == detallerecepcionid);
        if (detallerecepcion == null)
        {
            return NotFound();
        }

        return View(detallerecepcion);
    }

    // GET: DETALLERECEPCIONS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: DETALLERECEPCIONS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("DetalleRecepcionId,RecepcionId,DetalleCompraId,CantidadRecibida,CantidadDanada,Observaciones,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,DetalleCompra,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Recepcion")] DetalleRecepcion detallerecepcion)
    {
        if (ModelState.IsValid)
        {
            _context.Add(detallerecepcion);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(detallerecepcion);
    }

    // GET: DETALLERECEPCIONS/Edit/5
    public async Task<IActionResult> Edit(int? detallerecepcionid)
    {
        if (detallerecepcionid == null)
        {
            return NotFound();
        }

        var detallerecepcion = await _context.DetalleRecepcions.FindAsync(detallerecepcionid);
        if (detallerecepcion == null)
        {
            return NotFound();
        }
        return View(detallerecepcion);
    }

    // POST: DETALLERECEPCIONS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? detallerecepcionid, [Bind("DetalleRecepcionId,RecepcionId,DetalleCompraId,CantidadRecibida,CantidadDanada,Observaciones,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,DetalleCompra,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Recepcion")] DetalleRecepcion detallerecepcion)
    {
        if (detallerecepcionid != detallerecepcion.DetalleRecepcionId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(detallerecepcion);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DetalleRecepcionExists(detallerecepcion.DetalleRecepcionId))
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
        return View(detallerecepcion);
    }

    // GET: DETALLERECEPCIONS/Delete/5
    public async Task<IActionResult> Delete(int? detallerecepcionid)
    {
        if (detallerecepcionid == null)
        {
            return NotFound();
        }

        var detallerecepcion = await _context.DetalleRecepcions
            .FirstOrDefaultAsync(m => m.DetalleRecepcionId == detallerecepcionid);
        if (detallerecepcion == null)
        {
            return NotFound();
        }

        return View(detallerecepcion);
    }

    // POST: DETALLERECEPCIONS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? detallerecepcionid)
    {
        var detallerecepcion = await _context.DetalleRecepcions.FindAsync(detallerecepcionid);
        if (detallerecepcion != null)
        {
            _context.DetalleRecepcions.Remove(detallerecepcion);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool DetalleRecepcionExists(int? detallerecepcionid)
    {
        return _context.DetalleRecepcions.Any(e => e.DetalleRecepcionId == detallerecepcionid);
    }
}
