
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class RolPermisoController : Controller
{
    private readonly TiendaMueblesContext _context;

    public RolPermisoController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: ROLPERMISOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.RolPermisos.ToListAsync());
    }

    // GET: ROLPERMISOS/Details/5
    public async Task<IActionResult> Details(int? rolid)
    {
        if (rolid == null)
        {
            return NotFound();
        }

        var rolpermiso = await _context.RolPermisos
            .FirstOrDefaultAsync(m => m.RolId == rolid);
        if (rolpermiso == null)
        {
            return NotFound();
        }

        return View(rolpermiso);
    }

    // GET: ROLPERMISOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ROLPERMISOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("RolId,PermisoId,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Permiso,Rol")] RolPermiso rolpermiso)
    {
        if (ModelState.IsValid)
        {
            _context.Add(rolpermiso);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(rolpermiso);
    }

    // GET: ROLPERMISOS/Edit/5
    public async Task<IActionResult> Edit(int? rolid)
    {
        if (rolid == null)
        {
            return NotFound();
        }

        var rolpermiso = await _context.RolPermisos.FindAsync(rolid);
        if (rolpermiso == null)
        {
            return NotFound();
        }
        return View(rolpermiso);
    }

    // POST: ROLPERMISOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? rolid, [Bind("RolId,PermisoId,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Permiso,Rol")] RolPermiso rolpermiso)
    {
        if (rolid != rolpermiso.RolId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(rolpermiso);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RolPermisoExists(rolpermiso.RolId))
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
        return View(rolpermiso);
    }

    // GET: ROLPERMISOS/Delete/5
    public async Task<IActionResult> Delete(int? rolid)
    {
        if (rolid == null)
        {
            return NotFound();
        }

        var rolpermiso = await _context.RolPermisos
            .FirstOrDefaultAsync(m => m.RolId == rolid);
        if (rolpermiso == null)
        {
            return NotFound();
        }

        return View(rolpermiso);
    }

    // POST: ROLPERMISOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? rolid)
    {
        var rolpermiso = await _context.RolPermisos.FindAsync(rolid);
        if (rolpermiso != null)
        {
            _context.RolPermisos.Remove(rolpermiso);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool RolPermisoExists(int? rolid)
    {
        return _context.RolPermisos.Any(e => e.RolId == rolid);
    }
}
