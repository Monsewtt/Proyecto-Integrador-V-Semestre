
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class AlmaceneController : Controller
{
    private readonly TiendaMueblesContext _context;

    public AlmaceneController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: ALMACENES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Almacenes.ToListAsync());
    }

    // GET: ALMACENES/Details/5
    public async Task<IActionResult> Details(int? almacenid)
    {
        if (almacenid == null)
        {
            return NotFound();
        }

        var almacene = await _context.Almacenes
            .FirstOrDefaultAsync(m => m.AlmacenId == almacenid);
        if (almacene == null)
        {
            return NotFound();
        }

        return View(almacene);
    }

    // GET: ALMACENES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ALMACENES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("AlmacenId,SucursalId,Nombre,Direccion,Capacidad,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Compras,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Inventarios,Sucursal,UbicacionesAlmacens")] Almacene almacene)
    {
        if (ModelState.IsValid)
        {
            _context.Add(almacene);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(almacene);
    }

    // GET: ALMACENES/Edit/5
    public async Task<IActionResult> Edit(int? almacenid)
    {
        if (almacenid == null)
        {
            return NotFound();
        }

        var almacene = await _context.Almacenes.FindAsync(almacenid);
        if (almacene == null)
        {
            return NotFound();
        }
        return View(almacene);
    }

    // POST: ALMACENES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? almacenid, [Bind("AlmacenId,SucursalId,Nombre,Direccion,Capacidad,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Compras,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Inventarios,Sucursal,UbicacionesAlmacens")] Almacene almacene)
    {
        if (almacenid != almacene.AlmacenId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(almacene);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AlmaceneExists(almacene.AlmacenId))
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
        return View(almacene);
    }

    // GET: ALMACENES/Delete/5
    public async Task<IActionResult> Delete(int? almacenid)
    {
        if (almacenid == null)
        {
            return NotFound();
        }

        var almacene = await _context.Almacenes
            .FirstOrDefaultAsync(m => m.AlmacenId == almacenid);
        if (almacene == null)
        {
            return NotFound();
        }

        return View(almacene);
    }

    // POST: ALMACENES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? almacenid)
    {
        var almacene = await _context.Almacenes.FindAsync(almacenid);
        if (almacene != null)
        {
            _context.Almacenes.Remove(almacene);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool AlmaceneExists(int? almacenid)
    {
        return _context.Almacenes.Any(e => e.AlmacenId == almacenid);
    }
}
