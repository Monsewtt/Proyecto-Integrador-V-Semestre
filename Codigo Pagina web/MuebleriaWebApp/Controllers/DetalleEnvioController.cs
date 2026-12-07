
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class DetalleEnvioController : Controller
{
    private readonly TiendaMueblesContext _context;

    public DetalleEnvioController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: DETALLEENVIOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.DetalleEnvios.ToListAsync());
    }

    // GET: DETALLEENVIOS/Details/5
    public async Task<IActionResult> Details(int? detalleenvioid)
    {
        if (detalleenvioid == null)
        {
            return NotFound();
        }

        var detalleenvio = await _context.DetalleEnvios
            .FirstOrDefaultAsync(m => m.DetalleEnvioId == detalleenvioid);
        if (detalleenvio == null)
        {
            return NotFound();
        }

        return View(detalleenvio);
    }

    // GET: DETALLEENVIOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: DETALLEENVIOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("DetalleEnvioId,EnvioId,DetalleVentaId,Cantidad,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,DetalleVenta,Envio,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation")] DetalleEnvio detalleenvio)
    {
        if (ModelState.IsValid)
        {
            _context.Add(detalleenvio);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(detalleenvio);
    }

    // GET: DETALLEENVIOS/Edit/5
    public async Task<IActionResult> Edit(int? detalleenvioid)
    {
        if (detalleenvioid == null)
        {
            return NotFound();
        }

        var detalleenvio = await _context.DetalleEnvios.FindAsync(detalleenvioid);
        if (detalleenvio == null)
        {
            return NotFound();
        }
        return View(detalleenvio);
    }

    // POST: DETALLEENVIOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? detalleenvioid, [Bind("DetalleEnvioId,EnvioId,DetalleVentaId,Cantidad,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,DetalleVenta,Envio,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation")] DetalleEnvio detalleenvio)
    {
        if (detalleenvioid != detalleenvio.DetalleEnvioId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(detalleenvio);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DetalleEnvioExists(detalleenvio.DetalleEnvioId))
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
        return View(detalleenvio);
    }

    // GET: DETALLEENVIOS/Delete/5
    public async Task<IActionResult> Delete(int? detalleenvioid)
    {
        if (detalleenvioid == null)
        {
            return NotFound();
        }

        var detalleenvio = await _context.DetalleEnvios
            .FirstOrDefaultAsync(m => m.DetalleEnvioId == detalleenvioid);
        if (detalleenvio == null)
        {
            return NotFound();
        }

        return View(detalleenvio);
    }

    // POST: DETALLEENVIOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? detalleenvioid)
    {
        var detalleenvio = await _context.DetalleEnvios.FindAsync(detalleenvioid);
        if (detalleenvio != null)
        {
            _context.DetalleEnvios.Remove(detalleenvio);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool DetalleEnvioExists(int? detalleenvioid)
    {
        return _context.DetalleEnvios.Any(e => e.DetalleEnvioId == detalleenvioid);
    }
}
