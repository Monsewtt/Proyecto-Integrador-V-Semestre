
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class PermisoController : Controller
{
    private readonly TiendaMueblesContext _context;

    public PermisoController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: PERMISOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Permisos.ToListAsync());
    }

    // GET: PERMISOS/Details/5
    public async Task<IActionResult> Details(int? permisoid)
    {
        if (permisoid == null)
        {
            return NotFound();
        }

        var permiso = await _context.Permisos
            .FirstOrDefaultAsync(m => m.PermisoId == permisoid);
        if (permiso == null)
        {
            return NotFound();
        }

        return View(permiso);
    }

    // GET: PERMISOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PERMISOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("PermisoId,Nombre,Descripcion,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,RolPermisos")] Permiso permiso)
    {
        if (ModelState.IsValid)
        {
            _context.Add(permiso);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(permiso);
    }

    // GET: PERMISOS/Edit/5
    public async Task<IActionResult> Edit(int? permisoid)
    {
        if (permisoid == null)
        {
            return NotFound();
        }

        var permiso = await _context.Permisos.FindAsync(permisoid);
        if (permiso == null)
        {
            return NotFound();
        }
        return View(permiso);
    }

    // POST: PERMISOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? permisoid, [Bind("PermisoId,Nombre,Descripcion,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,RolPermisos")] Permiso permiso)
    {
        if (permisoid != permiso.PermisoId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(permiso);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PermisoExists(permiso.PermisoId))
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
        return View(permiso);
    }

    // GET: PERMISOS/Delete/5
    public async Task<IActionResult> Delete(int? permisoid)
    {
        if (permisoid == null)
        {
            return NotFound();
        }

        var permiso = await _context.Permisos
            .FirstOrDefaultAsync(m => m.PermisoId == permisoid);
        if (permiso == null)
        {
            return NotFound();
        }

        return View(permiso);
    }

    // POST: PERMISOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? permisoid)
    {
        var permiso = await _context.Permisos.FindAsync(permisoid);
        if (permiso != null)
        {
            _context.Permisos.Remove(permiso);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool PermisoExists(int? permisoid)
    {
        return _context.Permisos.Any(e => e.PermisoId == permisoid);
    }
}
