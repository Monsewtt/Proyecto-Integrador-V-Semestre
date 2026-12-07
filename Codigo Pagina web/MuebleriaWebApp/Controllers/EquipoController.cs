
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class EquipoController : Controller
{
    private readonly TiendaMueblesContext _context;

    public EquipoController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: EQUIPOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Equipos.ToListAsync());
    }

    // GET: EQUIPOS/Details/5
    public async Task<IActionResult> Details(int? idcomputer)
    {
        if (idcomputer == null)
        {
            return NotFound();
        }

        var equipo = await _context.Equipos
            .FirstOrDefaultAsync(m => m.IdComputer == idcomputer);
        if (equipo == null)
        {
            return NotFound();
        }

        return View(equipo);
    }

    // GET: EQUIPOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: EQUIPOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdComputer,NombreEquipo,IdentificadorEquipo,SistemaOperativo,Descripcion,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,BitacoraAuditoria,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation")] Equipo equipo)
    {
        if (ModelState.IsValid)
        {
            _context.Add(equipo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(equipo);
    }

    // GET: EQUIPOS/Edit/5
    public async Task<IActionResult> Edit(int? idcomputer)
    {
        if (idcomputer == null)
        {
            return NotFound();
        }

        var equipo = await _context.Equipos.FindAsync(idcomputer);
        if (equipo == null)
        {
            return NotFound();
        }
        return View(equipo);
    }

    // POST: EQUIPOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idcomputer, [Bind("IdComputer,NombreEquipo,IdentificadorEquipo,SistemaOperativo,Descripcion,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,BitacoraAuditoria,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation")] Equipo equipo)
    {
        if (idcomputer != equipo.IdComputer)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(equipo);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EquipoExists(equipo.IdComputer))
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
        return View(equipo);
    }

    // GET: EQUIPOS/Delete/5
    public async Task<IActionResult> Delete(int? idcomputer)
    {
        if (idcomputer == null)
        {
            return NotFound();
        }

        var equipo = await _context.Equipos
            .FirstOrDefaultAsync(m => m.IdComputer == idcomputer);
        if (equipo == null)
        {
            return NotFound();
        }

        return View(equipo);
    }

    // POST: EQUIPOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idcomputer)
    {
        var equipo = await _context.Equipos.FindAsync(idcomputer);
        if (equipo != null)
        {
            _context.Equipos.Remove(equipo);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool EquipoExists(int? idcomputer)
    {
        return _context.Equipos.Any(e => e.IdComputer == idcomputer);
    }
}
