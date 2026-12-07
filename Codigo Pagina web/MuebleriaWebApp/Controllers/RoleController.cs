
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class RoleController : Controller
{
    private readonly TiendaMueblesContext _context;

    public RoleController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: ROLES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Roles.ToListAsync());
    }

    // GET: ROLES/Details/5
    public async Task<IActionResult> Details(int? rolid)
    {
        if (rolid == null)
        {
            return NotFound();
        }

        var role = await _context.Roles
            .FirstOrDefaultAsync(m => m.RolId == rolid);
        if (role == null)
        {
            return NotFound();
        }

        return View(role);
    }

    // GET: ROLES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ROLES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("RolId,Nombre,Descripcion,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,RolPermisos,Usuarios")] Role role)
    {
        if (ModelState.IsValid)
        {
            _context.Add(role);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(role);
    }

    // GET: ROLES/Edit/5
    public async Task<IActionResult> Edit(int? rolid)
    {
        if (rolid == null)
        {
            return NotFound();
        }

        var role = await _context.Roles.FindAsync(rolid);
        if (role == null)
        {
            return NotFound();
        }
        return View(role);
    }

    // POST: ROLES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? rolid, [Bind("RolId,Nombre,Descripcion,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,RolPermisos,Usuarios")] Role role)
    {
        if (rolid != role.RolId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(role);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RoleExists(role.RolId))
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
        return View(role);
    }

    // GET: ROLES/Delete/5
    public async Task<IActionResult> Delete(int? rolid)
    {
        if (rolid == null)
        {
            return NotFound();
        }

        var role = await _context.Roles
            .FirstOrDefaultAsync(m => m.RolId == rolid);
        if (role == null)
        {
            return NotFound();
        }

        return View(role);
    }

    // POST: ROLES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? rolid)
    {
        var role = await _context.Roles.FindAsync(rolid);
        if (role != null)
        {
            _context.Roles.Remove(role);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool RoleExists(int? rolid)
    {
        return _context.Roles.Any(e => e.RolId == rolid);
    }
}
