
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class VariantesProductoController : Controller
{
    private readonly TiendaMueblesContext _context;

    public VariantesProductoController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: VARIANTESPRODUCTOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.VariantesProductos.ToListAsync());
    }

    // GET: VARIANTESPRODUCTOS/Details/5
    public async Task<IActionResult> Details(int? varianteid)
    {
        if (varianteid == null)
        {
            return NotFound();
        }

        var variantesproducto = await _context.VariantesProductos
            .FirstOrDefaultAsync(m => m.VarianteId == varianteid);
        if (variantesproducto == null)
        {
            return NotFound();
        }

        return View(variantesproducto);
    }

    // GET: VARIANTESPRODUCTOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: VARIANTESPRODUCTOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("VarianteId,ProductoId,ColorId,AcabadoId,EstiloId,Sku,PrecioAdicional,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Acabado,Color,DetalleCompras,DetalleCotizacions,DetalleVenta,Estilo,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Inventarios,Producto")] VariantesProducto variantesproducto)
    {
        if (ModelState.IsValid)
        {
            _context.Add(variantesproducto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(variantesproducto);
    }

    // GET: VARIANTESPRODUCTOS/Edit/5
    public async Task<IActionResult> Edit(int? varianteid)
    {
        if (varianteid == null)
        {
            return NotFound();
        }

        var variantesproducto = await _context.VariantesProductos.FindAsync(varianteid);
        if (variantesproducto == null)
        {
            return NotFound();
        }
        return View(variantesproducto);
    }

    // POST: VARIANTESPRODUCTOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? varianteid, [Bind("VarianteId,ProductoId,ColorId,AcabadoId,EstiloId,Sku,PrecioAdicional,Estado,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,Acabado,Color,DetalleCompras,DetalleCotizacions,DetalleVenta,Estilo,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Inventarios,Producto")] VariantesProducto variantesproducto)
    {
        if (varianteid != variantesproducto.VarianteId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(variantesproducto);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VariantesProductoExists(variantesproducto.VarianteId))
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
        return View(variantesproducto);
    }

    // GET: VARIANTESPRODUCTOS/Delete/5
    public async Task<IActionResult> Delete(int? varianteid)
    {
        if (varianteid == null)
        {
            return NotFound();
        }

        var variantesproducto = await _context.VariantesProductos
            .FirstOrDefaultAsync(m => m.VarianteId == varianteid);
        if (variantesproducto == null)
        {
            return NotFound();
        }

        return View(variantesproducto);
    }

    // POST: VARIANTESPRODUCTOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? varianteid)
    {
        var variantesproducto = await _context.VariantesProductos.FindAsync(varianteid);
        if (variantesproducto != null)
        {
            _context.VariantesProductos.Remove(variantesproducto);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool VariantesProductoExists(int? varianteid)
    {
        return _context.VariantesProductos.Any(e => e.VarianteId == varianteid);
    }
}
