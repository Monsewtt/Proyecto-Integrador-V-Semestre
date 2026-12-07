
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class BitacoraAuditoriumController : Controller
{
    private readonly TiendaMueblesContext _context;

    public BitacoraAuditoriumController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: BITACORAAUDITORIUMS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.BitacoraAuditoria.ToListAsync());
    }

    // GET: BITACORAAUDITORIUMS/Details/5
    public async Task<IActionResult> Details(int? idaudit)
    {
        if (idaudit == null)
        {
            return NotFound();
        }

        var bitacoraauditorium = await _context.BitacoraAuditoria
            .FirstOrDefaultAsync(m => m.IdAudit == idaudit);
        if (bitacoraauditorium == null)
        {
            return NotFound();
        }

        return View(bitacoraauditorium);
    }

    // GET: BITACORAAUDITORIUMS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: BITACORAAUDITORIUMS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdAudit,IdUser,IdComputer,TableName,RecordId,ActionType,DateAction,OldValues,NewValues,IpAddress,SessionId,ApplicationName,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdComputerNavigation,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserNavigation,IdUserUpdateNavigation")] BitacoraAuditorium bitacoraauditorium)
    {
        if (ModelState.IsValid)
        {
            _context.Add(bitacoraauditorium);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(bitacoraauditorium);
    }

    // GET: BITACORAAUDITORIUMS/Edit/5
    public async Task<IActionResult> Edit(int? idaudit)
    {
        if (idaudit == null)
        {
            return NotFound();
        }

        var bitacoraauditorium = await _context.BitacoraAuditoria.FindAsync(idaudit);
        if (bitacoraauditorium == null)
        {
            return NotFound();
        }
        return View(bitacoraauditorium);
    }

    // POST: BITACORAAUDITORIUMS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idaudit, [Bind("IdAudit,IdUser,IdComputer,TableName,RecordId,ActionType,DateAction,OldValues,NewValues,IpAddress,SessionId,ApplicationName,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdComputerNavigation,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserNavigation,IdUserUpdateNavigation")] BitacoraAuditorium bitacoraauditorium)
    {
        if (idaudit != bitacoraauditorium.IdAudit)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(bitacoraauditorium);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BitacoraAuditoriumExists(bitacoraauditorium.IdAudit))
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
        return View(bitacoraauditorium);
    }

    // GET: BITACORAAUDITORIUMS/Delete/5
    public async Task<IActionResult> Delete(int? idaudit)
    {
        if (idaudit == null)
        {
            return NotFound();
        }

        var bitacoraauditorium = await _context.BitacoraAuditoria
            .FirstOrDefaultAsync(m => m.IdAudit == idaudit);
        if (bitacoraauditorium == null)
        {
            return NotFound();
        }

        return View(bitacoraauditorium);
    }

    // POST: BITACORAAUDITORIUMS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idaudit)
    {
        var bitacoraauditorium = await _context.BitacoraAuditoria.FindAsync(idaudit);
        if (bitacoraauditorium != null)
        {
            _context.BitacoraAuditoria.Remove(bitacoraauditorium);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool BitacoraAuditoriumExists(int? idaudit)
    {
        return _context.BitacoraAuditoria.Any(e => e.IdAudit == idaudit);
    }
}
