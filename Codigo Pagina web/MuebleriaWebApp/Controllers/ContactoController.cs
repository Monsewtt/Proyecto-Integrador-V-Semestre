
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class ContactoController : Controller
{
    private readonly TiendaMueblesContext _context;

    public ContactoController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: CONTACTOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Contactos.ToListAsync());
    }

    // GET: CONTACTOS/Details/5
    public async Task<IActionResult> Details(int? contactoid)
    {
        if (contactoid == null)
        {
            return NotFound();
        }

        var contacto = await _context.Contactos
            .FirstOrDefaultAsync(m => m.ContactoId == contactoid);
        if (contacto == null)
        {
            return NotFound();
        }

        return View(contacto);
    }

    // GET: CONTACTOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CONTACTOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ContactoId,ClienteId,ProveedorId,NombreContacto,Telefono,Correo,Cargo,TipoContacto,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Cliente,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Proveedor")] Contacto contacto)
    {
        if (ModelState.IsValid)
        {
            _context.Add(contacto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(contacto);
    }

    // GET: CONTACTOS/Edit/5
    public async Task<IActionResult> Edit(int? contactoid)
    {
        if (contactoid == null)
        {
            return NotFound();
        }

        var contacto = await _context.Contactos.FindAsync(contactoid);
        if (contacto == null)
        {
            return NotFound();
        }
        return View(contacto);
    }

    // POST: CONTACTOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? contactoid, [Bind("ContactoId,ClienteId,ProveedorId,NombreContacto,Telefono,Correo,Cargo,TipoContacto,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Cliente,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Proveedor")] Contacto contacto)
    {
        if (contactoid != contacto.ContactoId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(contacto);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ContactoExists(contacto.ContactoId))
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
        return View(contacto);
    }

    // GET: CONTACTOS/Delete/5
    public async Task<IActionResult> Delete(int? contactoid)
    {
        if (contactoid == null)
        {
            return NotFound();
        }

        var contacto = await _context.Contactos
            .FirstOrDefaultAsync(m => m.ContactoId == contactoid);
        if (contacto == null)
        {
            return NotFound();
        }

        return View(contacto);
    }

    // POST: CONTACTOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? contactoid)
    {
        var contacto = await _context.Contactos.FindAsync(contactoid);
        if (contacto != null)
        {
            _context.Contactos.Remove(contacto);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ContactoExists(int? contactoid)
    {
        return _context.Contactos.Any(e => e.ContactoId == contactoid);
    }
}
