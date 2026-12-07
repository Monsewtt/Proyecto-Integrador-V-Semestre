
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class TransportistaController : Controller
{
    private readonly TiendaMueblesContext _context;

    public TransportistaController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: TRANSPORTISTAS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Transportistas.ToListAsync());
    }

    // GET: TRANSPORTISTAS/Details/5
    public async Task<IActionResult> Details(int? transportistaid)
    {
        if (transportistaid == null)
        {
            return NotFound();
        }

        var transportista = await _context.Transportistas
            .FirstOrDefaultAsync(m => m.TransportistaId == transportistaid);
        if (transportista == null)
        {
            return NotFound();
        }

        return View(transportista);
    }

    // GET: TRANSPORTISTAS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: TRANSPORTISTAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("TransportistaId,Nombre,Telefono,Correo,TipoServicio,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Envios,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation")] Transportista transportista)
    {
        if (ModelState.IsValid)
        {
            _context.Add(transportista);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(transportista);
    }

    // GET: TRANSPORTISTAS/Edit/5
    public async Task<IActionResult> Edit(int? transportistaid)
    {
        if (transportistaid == null)
        {
            return NotFound();
        }

        var transportista = await _context.Transportistas.FindAsync(transportistaid);
        if (transportista == null)
        {
            return NotFound();
        }
        return View(transportista);
    }

    // POST: TRANSPORTISTAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? transportistaid, [Bind("TransportistaId,Nombre,Telefono,Correo,TipoServicio,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Envios,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation")] Transportista transportista)
    {
        if (transportistaid != transportista.TransportistaId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(transportista);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TransportistaExists(transportista.TransportistaId))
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
        return View(transportista);
    }

    // GET: TRANSPORTISTAS/Delete/5
    public async Task<IActionResult> Delete(int? transportistaid)
    {
        if (transportistaid == null)
        {
            return NotFound();
        }

        var transportista = await _context.Transportistas
            .FirstOrDefaultAsync(m => m.TransportistaId == transportistaid);
        if (transportista == null)
        {
            return NotFound();
        }

        return View(transportista);
    }

    // POST: TRANSPORTISTAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? transportistaid)
    {
        var transportista = await _context.Transportistas.FindAsync(transportistaid);
        if (transportista != null)
        {
            _context.Transportistas.Remove(transportista);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool TransportistaExists(int? transportistaid)
    {
        return _context.Transportistas.Any(e => e.TransportistaId == transportistaid);
    }
}
