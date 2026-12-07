
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class EnvioController : Controller
{
    private readonly TiendaMueblesContext _context;

    public EnvioController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: ENVIOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Envios.ToListAsync());
    }

    // GET: ENVIOS/Details/5
    public async Task<IActionResult> Details(int? envioid)
    {
        if (envioid == null)
        {
            return NotFound();
        }

        var envio = await _context.Envios
            .FirstOrDefaultAsync(m => m.EnvioId == envioid);
        if (envio == null)
        {
            return NotFound();
        }

        return View(envio);
    }

    // GET: ENVIOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ENVIOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("EnvioId,VentaId,TransportistaId,DireccionId,FechaSalida,FechaEntregaEstimada,FechaEntregaReal,CostoEnvio,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,DetalleEnvios,Direccion,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Transportista,Venta")] Envio envio)
    {
        if (ModelState.IsValid)
        {
            _context.Add(envio);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(envio);
    }

    // GET: ENVIOS/Edit/5
    public async Task<IActionResult> Edit(int? envioid)
    {
        if (envioid == null)
        {
            return NotFound();
        }

        var envio = await _context.Envios.FindAsync(envioid);
        if (envio == null)
        {
            return NotFound();
        }
        return View(envio);
    }

    // POST: ENVIOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? envioid, [Bind("EnvioId,VentaId,TransportistaId,DireccionId,FechaSalida,FechaEntregaEstimada,FechaEntregaReal,CostoEnvio,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,DetalleEnvios,Direccion,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Transportista,Venta")] Envio envio)
    {
        if (envioid != envio.EnvioId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(envio);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EnvioExists(envio.EnvioId))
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
        return View(envio);
    }

    // GET: ENVIOS/Delete/5
    public async Task<IActionResult> Delete(int? envioid)
    {
        if (envioid == null)
        {
            return NotFound();
        }

        var envio = await _context.Envios
            .FirstOrDefaultAsync(m => m.EnvioId == envioid);
        if (envio == null)
        {
            return NotFound();
        }

        return View(envio);
    }

    // POST: ENVIOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? envioid)
    {
        var envio = await _context.Envios.FindAsync(envioid);
        if (envio != null)
        {
            _context.Envios.Remove(envio);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool EnvioExists(int? envioid)
    {
        return _context.Envios.Any(e => e.EnvioId == envioid);
    }
}
