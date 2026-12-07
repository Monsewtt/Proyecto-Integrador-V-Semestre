
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class RecepcionesCompraController : Controller
{
    private readonly TiendaMueblesContext _context;

    public RecepcionesCompraController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: RECEPCIONESCOMPRAS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.RecepcionesCompras.ToListAsync());
    }

    // GET: RECEPCIONESCOMPRAS/Details/5
    public async Task<IActionResult> Details(int? recepcionid)
    {
        if (recepcionid == null)
        {
            return NotFound();
        }

        var recepcionescompra = await _context.RecepcionesCompras
            .FirstOrDefaultAsync(m => m.RecepcionId == recepcionid);
        if (recepcionescompra == null)
        {
            return NotFound();
        }

        return View(recepcionescompra);
    }

    // GET: RECEPCIONESCOMPRAS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: RECEPCIONESCOMPRAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("RecepcionId,CompraId,EmpleadoId,FechaRecepcion,Observaciones,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Compra,DetalleRecepcions,Empleado,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation")] RecepcionesCompra recepcionescompra)
    {
        if (ModelState.IsValid)
        {
            _context.Add(recepcionescompra);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(recepcionescompra);
    }

    // GET: RECEPCIONESCOMPRAS/Edit/5
    public async Task<IActionResult> Edit(int? recepcionid)
    {
        if (recepcionid == null)
        {
            return NotFound();
        }

        var recepcionescompra = await _context.RecepcionesCompras.FindAsync(recepcionid);
        if (recepcionescompra == null)
        {
            return NotFound();
        }
        return View(recepcionescompra);
    }

    // POST: RECEPCIONESCOMPRAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? recepcionid, [Bind("RecepcionId,CompraId,EmpleadoId,FechaRecepcion,Observaciones,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Compra,DetalleRecepcions,Empleado,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation")] RecepcionesCompra recepcionescompra)
    {
        if (recepcionid != recepcionescompra.RecepcionId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(recepcionescompra);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RecepcionesCompraExists(recepcionescompra.RecepcionId))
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
        return View(recepcionescompra);
    }

    // GET: RECEPCIONESCOMPRAS/Delete/5
    public async Task<IActionResult> Delete(int? recepcionid)
    {
        if (recepcionid == null)
        {
            return NotFound();
        }

        var recepcionescompra = await _context.RecepcionesCompras
            .FirstOrDefaultAsync(m => m.RecepcionId == recepcionid);
        if (recepcionescompra == null)
        {
            return NotFound();
        }

        return View(recepcionescompra);
    }

    // POST: RECEPCIONESCOMPRAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? recepcionid)
    {
        var recepcionescompra = await _context.RecepcionesCompras.FindAsync(recepcionid);
        if (recepcionescompra != null)
        {
            _context.RecepcionesCompras.Remove(recepcionescompra);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool RecepcionesCompraExists(int? recepcionid)
    {
        return _context.RecepcionesCompras.Any(e => e.RecepcionId == recepcionid);
    }
}
