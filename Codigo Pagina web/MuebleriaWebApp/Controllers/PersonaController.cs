
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class PersonaController : Controller
{
    private readonly TiendaMueblesContext _context;

    public PersonaController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: PERSONAS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Personas.ToListAsync());
    }

    // GET: PERSONAS/Details/5
    public async Task<IActionResult> Details(int? personaid)
    {
        if (personaid == null)
        {
            return NotFound();
        }

        var persona = await _context.Personas
            .FirstOrDefaultAsync(m => m.PersonaId == personaid);
        if (persona == null)
        {
            return NotFound();
        }

        return View(persona);
    }

    // GET: PERSONAS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PERSONAS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("PersonaId,Nombre,ApellidoPaterno,ApellidoMaterno,Telefono,Correo,FechaNacimiento,FechaRegistro,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Cliente,Empleado,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation")] Persona persona)
    {
        if (ModelState.IsValid)
        {
            _context.Add(persona);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(persona);
    }

    // GET: PERSONAS/Edit/5
    public async Task<IActionResult> Edit(int? personaid)
    {
        if (personaid == null)
        {
            return NotFound();
        }

        var persona = await _context.Personas.FindAsync(personaid);
        if (persona == null)
        {
            return NotFound();
        }
        return View(persona);
    }

    // POST: PERSONAS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? personaid, [Bind("PersonaId,Nombre,ApellidoPaterno,ApellidoMaterno,Telefono,Correo,FechaNacimiento,FechaRegistro,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Cliente,Empleado,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation")] Persona persona)
    {
        if (personaid != persona.PersonaId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(persona);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PersonaExists(persona.PersonaId))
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
        return View(persona);
    }

    // GET: PERSONAS/Delete/5
    public async Task<IActionResult> Delete(int? personaid)
    {
        if (personaid == null)
        {
            return NotFound();
        }

        var persona = await _context.Personas
            .FirstOrDefaultAsync(m => m.PersonaId == personaid);
        if (persona == null)
        {
            return NotFound();
        }

        return View(persona);
    }

    // POST: PERSONAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? personaid)
    {
        var persona = await _context.Personas.FindAsync(personaid);
        if (persona != null)
        {
            _context.Personas.Remove(persona);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool PersonaExists(int? personaid)
    {
        return _context.Personas.Any(e => e.PersonaId == personaid);
    }
}
