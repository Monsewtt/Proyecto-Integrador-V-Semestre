
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class DescuentoController : Controller
{
    private readonly TiendaMueblesContext _context;

    public DescuentoController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: DESCUENTOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Descuentos.ToListAsync());
    }

    // GET: DESCUENTOS/Details/5
    public async Task<IActionResult> Details(int? descuentoid)
    {
        if (descuentoid == null)
        {
            return NotFound();
        }

        var descuento = await _context.Descuentos
            .FirstOrDefaultAsync(m => m.DescuentoId == descuentoid);
        if (descuento == null)
        {
            return NotFound();
        }

        return View(descuento);
    }

    // GET: DESCUENTOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: DESCUENTOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("DescuentoId,Nombre,Porcentaje,FechaInicio,FechaFin,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,ProductoDescuentos")] Descuento descuento)
    {
        if (ModelState.IsValid)
        {
            _context.Add(descuento);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(descuento);
    }

    // GET: DESCUENTOS/Edit/5
    public async Task<IActionResult> Edit(int? descuentoid)
    {
        if (descuentoid == null)
        {
            return NotFound();
        }

        var descuento = await _context.Descuentos.FindAsync(descuentoid);
        if (descuento == null)
        {
            return NotFound();
        }
        return View(descuento);
    }

    // POST: DESCUENTOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? descuentoid, [Bind("DescuentoId,Nombre,Porcentaje,FechaInicio,FechaFin,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,ProductoDescuentos")] Descuento descuento)
    {
        if (descuentoid != descuento.DescuentoId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(descuento);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DescuentoExists(descuento.DescuentoId))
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
        return View(descuento);
    }

    // GET: DESCUENTOS/Delete/5
    public async Task<IActionResult> Delete(int? descuentoid)
    {
        if (descuentoid == null)
        {
            return NotFound();
        }

        var descuento = await _context.Descuentos
            .FirstOrDefaultAsync(m => m.DescuentoId == descuentoid);
        if (descuento == null)
        {
            return NotFound();
        }

        return View(descuento);
    }

    // POST: DESCUENTOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? descuentoid)
    {
        var descuento = await _context.Descuentos.FindAsync(descuentoid);
        if (descuento != null)
        {
            _context.Descuentos.Remove(descuento);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool DescuentoExists(int? descuentoid)
    {
        return _context.Descuentos.Any(e => e.DescuentoId == descuentoid);
    }
}
