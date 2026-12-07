
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class ProveedoreController : Controller
{
    private readonly TiendaMueblesContext _context;

    public ProveedoreController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: PROVEEDORES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Proveedores.ToListAsync());
    }

    // GET: PROVEEDORES/Details/5
    public async Task<IActionResult> Details(int? proveedorid)
    {
        if (proveedorid == null)
        {
            return NotFound();
        }

        var proveedore = await _context.Proveedores
            .FirstOrDefaultAsync(m => m.ProveedorId == proveedorid);
        if (proveedore == null)
        {
            return NotFound();
        }

        return View(proveedore);
    }

    // GET: PROVEEDORES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PROVEEDORES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ProveedorId,Nombre,Rfc,Telefono,Correo,SitioWeb,FechaRegistro,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Compras,Contactos,Direcciones,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation")] Proveedore proveedore)
    {
        if (ModelState.IsValid)
        {
            _context.Add(proveedore);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(proveedore);
    }

    // GET: PROVEEDORES/Edit/5
    public async Task<IActionResult> Edit(int? proveedorid)
    {
        if (proveedorid == null)
        {
            return NotFound();
        }

        var proveedore = await _context.Proveedores.FindAsync(proveedorid);
        if (proveedore == null)
        {
            return NotFound();
        }
        return View(proveedore);
    }

    // POST: PROVEEDORES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? proveedorid, [Bind("ProveedorId,Nombre,Rfc,Telefono,Correo,SitioWeb,FechaRegistro,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Compras,Contactos,Direcciones,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation")] Proveedore proveedore)
    {
        if (proveedorid != proveedore.ProveedorId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(proveedore);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProveedoreExists(proveedore.ProveedorId))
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
        return View(proveedore);
    }

    // GET: PROVEEDORES/Delete/5
    public async Task<IActionResult> Delete(int? proveedorid)
    {
        if (proveedorid == null)
        {
            return NotFound();
        }

        var proveedore = await _context.Proveedores
            .FirstOrDefaultAsync(m => m.ProveedorId == proveedorid);
        if (proveedore == null)
        {
            return NotFound();
        }

        return View(proveedore);
    }

    // POST: PROVEEDORES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? proveedorid)
    {
        var proveedore = await _context.Proveedores.FindAsync(proveedorid);
        if (proveedore != null)
        {
            _context.Proveedores.Remove(proveedore);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ProveedoreExists(int? proveedorid)
    {
        return _context.Proveedores.Any(e => e.ProveedorId == proveedorid);
    }
}
