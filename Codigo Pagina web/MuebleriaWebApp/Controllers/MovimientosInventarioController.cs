
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class MovimientosInventarioController : Controller
{
    private readonly TiendaMueblesContext _context;

    public MovimientosInventarioController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: MOVIMIENTOSINVENTARIOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.MovimientosInventarios.ToListAsync());
    }

    // GET: MOVIMIENTOSINVENTARIOS/Details/5
    public async Task<IActionResult> Details(int? movimientoid)
    {
        if (movimientoid == null)
        {
            return NotFound();
        }

        var movimientosinventario = await _context.MovimientosInventarios
            .FirstOrDefaultAsync(m => m.MovimientoId == movimientoid);
        if (movimientosinventario == null)
        {
            return NotFound();
        }

        return View(movimientosinventario);
    }

    // GET: MOVIMIENTOSINVENTARIOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: MOVIMIENTOSINVENTARIOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MovimientoId,InventarioId,TipoMovimientoId,EmpleadoId,Cantidad,FechaMovimiento,Motivo,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Empleado,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Inventario,TipoMovimiento")] MovimientosInventario movimientosinventario)
    {
        if (ModelState.IsValid)
        {
            _context.Add(movimientosinventario);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(movimientosinventario);
    }

    // GET: MOVIMIENTOSINVENTARIOS/Edit/5
    public async Task<IActionResult> Edit(int? movimientoid)
    {
        if (movimientoid == null)
        {
            return NotFound();
        }

        var movimientosinventario = await _context.MovimientosInventarios.FindAsync(movimientoid);
        if (movimientosinventario == null)
        {
            return NotFound();
        }
        return View(movimientosinventario);
    }

    // POST: MOVIMIENTOSINVENTARIOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? movimientoid, [Bind("MovimientoId,InventarioId,TipoMovimientoId,EmpleadoId,Cantidad,FechaMovimiento,Motivo,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Empleado,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Inventario,TipoMovimiento")] MovimientosInventario movimientosinventario)
    {
        if (movimientoid != movimientosinventario.MovimientoId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(movimientosinventario);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MovimientosInventarioExists(movimientosinventario.MovimientoId))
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
        return View(movimientosinventario);
    }

    // GET: MOVIMIENTOSINVENTARIOS/Delete/5
    public async Task<IActionResult> Delete(int? movimientoid)
    {
        if (movimientoid == null)
        {
            return NotFound();
        }

        var movimientosinventario = await _context.MovimientosInventarios
            .FirstOrDefaultAsync(m => m.MovimientoId == movimientoid);
        if (movimientosinventario == null)
        {
            return NotFound();
        }

        return View(movimientosinventario);
    }

    // POST: MOVIMIENTOSINVENTARIOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? movimientoid)
    {
        var movimientosinventario = await _context.MovimientosInventarios.FindAsync(movimientoid);
        if (movimientosinventario != null)
        {
            _context.MovimientosInventarios.Remove(movimientosinventario);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool MovimientosInventarioExists(int? movimientoid)
    {
        return _context.MovimientosInventarios.Any(e => e.MovimientoId == movimientoid);
    }
}
