
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class SucursaleController : Controller
{
    private readonly TiendaMueblesContext _context;

    public SucursaleController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: SUCURSALES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Sucursales.ToListAsync());
    }

    // GET: SUCURSALES/Details/5
    public async Task<IActionResult> Details(int? sucursalid)
    {
        if (sucursalid == null)
        {
            return NotFound();
        }

        var sucursale = await _context.Sucursales
            .FirstOrDefaultAsync(m => m.SucursalId == sucursalid);
        if (sucursale == null)
        {
            return NotFound();
        }

        return View(sucursale);
    }

    // GET: SUCURSALES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: SUCURSALES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("SucursalId,Nombre,Direccion,Telefono,Correo,Ciudad,Estado,FechaApertura,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Almacenes,Empleados,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Venta")] Sucursale sucursale)
    {
        if (ModelState.IsValid)
        {
            _context.Add(sucursale);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(sucursale);
    }

    // GET: SUCURSALES/Edit/5
    public async Task<IActionResult> Edit(int? sucursalid)
    {
        if (sucursalid == null)
        {
            return NotFound();
        }

        var sucursale = await _context.Sucursales.FindAsync(sucursalid);
        if (sucursale == null)
        {
            return NotFound();
        }
        return View(sucursale);
    }

    // POST: SUCURSALES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? sucursalid, [Bind("SucursalId,Nombre,Direccion,Telefono,Correo,Ciudad,Estado,FechaApertura,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Almacenes,Empleados,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Venta")] Sucursale sucursale)
    {
        if (sucursalid != sucursale.SucursalId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(sucursale);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SucursaleExists(sucursale.SucursalId))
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
        return View(sucursale);
    }

    // GET: SUCURSALES/Delete/5
    public async Task<IActionResult> Delete(int? sucursalid)
    {
        if (sucursalid == null)
        {
            return NotFound();
        }

        var sucursale = await _context.Sucursales
            .FirstOrDefaultAsync(m => m.SucursalId == sucursalid);
        if (sucursale == null)
        {
            return NotFound();
        }

        return View(sucursale);
    }

    // POST: SUCURSALES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? sucursalid)
    {
        var sucursale = await _context.Sucursales.FindAsync(sucursalid);
        if (sucursale != null)
        {
            _context.Sucursales.Remove(sucursale);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool SucursaleExists(int? sucursalid)
    {
        return _context.Sucursales.Any(e => e.SucursalId == sucursalid);
    }
}
