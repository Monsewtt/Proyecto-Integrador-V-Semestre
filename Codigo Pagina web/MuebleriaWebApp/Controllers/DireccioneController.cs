
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class DireccioneController : Controller
{
    private readonly TiendaMueblesContext _context;

    public DireccioneController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: DIRECCIONES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Direcciones.ToListAsync());
    }

    // GET: DIRECCIONES/Details/5
    public async Task<IActionResult> Details(int? direccionid)
    {
        if (direccionid == null)
        {
            return NotFound();
        }

        var direccione = await _context.Direcciones
            .FirstOrDefaultAsync(m => m.DireccionId == direccionid);
        if (direccione == null)
        {
            return NotFound();
        }

        return View(direccione);
    }

    // GET: DIRECCIONES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: DIRECCIONES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("DireccionId,ClienteId,ProveedorId,Calle,NumeroExterior,NumeroInterior,Colonia,Ciudad,Estado,CodigoPostal,Pais,Referencia,TipoDireccion,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Cliente,Envios,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Proveedor")] Direccione direccione)
    {
        if (ModelState.IsValid)
        {
            _context.Add(direccione);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(direccione);
    }

    // GET: DIRECCIONES/Edit/5
    public async Task<IActionResult> Edit(int? direccionid)
    {
        if (direccionid == null)
        {
            return NotFound();
        }

        var direccione = await _context.Direcciones.FindAsync(direccionid);
        if (direccione == null)
        {
            return NotFound();
        }
        return View(direccione);
    }

    // POST: DIRECCIONES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? direccionid, [Bind("DireccionId,ClienteId,ProveedorId,Calle,NumeroExterior,NumeroInterior,Colonia,Ciudad,Estado,CodigoPostal,Pais,Referencia,TipoDireccion,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Cliente,Envios,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Proveedor")] Direccione direccione)
    {
        if (direccionid != direccione.DireccionId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(direccione);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DireccioneExists(direccione.DireccionId))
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
        return View(direccione);
    }

    // GET: DIRECCIONES/Delete/5
    public async Task<IActionResult> Delete(int? direccionid)
    {
        if (direccionid == null)
        {
            return NotFound();
        }

        var direccione = await _context.Direcciones
            .FirstOrDefaultAsync(m => m.DireccionId == direccionid);
        if (direccione == null)
        {
            return NotFound();
        }

        return View(direccione);
    }

    // POST: DIRECCIONES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? direccionid)
    {
        var direccione = await _context.Direcciones.FindAsync(direccionid);
        if (direccione != null)
        {
            _context.Direcciones.Remove(direccione);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool DireccioneExists(int? direccionid)
    {
        return _context.Direcciones.Any(e => e.DireccionId == direccionid);
    }
}
