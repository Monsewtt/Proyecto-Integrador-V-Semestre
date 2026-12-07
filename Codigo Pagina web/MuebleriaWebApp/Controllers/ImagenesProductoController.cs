
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class ImagenesProductoController : Controller
{
    private readonly TiendaMueblesContext _context;

    public ImagenesProductoController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: IMAGENESPRODUCTOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.ImagenesProductos.ToListAsync());
    }

    // GET: IMAGENESPRODUCTOS/Details/5
    public async Task<IActionResult> Details(int? imagenid)
    {
        if (imagenid == null)
        {
            return NotFound();
        }

        var imagenesproducto = await _context.ImagenesProductos
            .FirstOrDefaultAsync(m => m.ImagenId == imagenid);
        if (imagenesproducto == null)
        {
            return NotFound();
        }

        return View(imagenesproducto);
    }

    // GET: IMAGENESPRODUCTOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: IMAGENESPRODUCTOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ImagenId,ProductoId,RutaImagen,Descripcion,ImagenPrincipal,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Producto")] ImagenesProducto imagenesproducto)
    {
        if (ModelState.IsValid)
        {
            _context.Add(imagenesproducto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(imagenesproducto);
    }

    // GET: IMAGENESPRODUCTOS/Edit/5
    public async Task<IActionResult> Edit(int? imagenid)
    {
        if (imagenid == null)
        {
            return NotFound();
        }

        var imagenesproducto = await _context.ImagenesProductos.FindAsync(imagenid);
        if (imagenesproducto == null)
        {
            return NotFound();
        }
        return View(imagenesproducto);
    }

    // POST: IMAGENESPRODUCTOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? imagenid, [Bind("ImagenId,ProductoId,RutaImagen,Descripcion,ImagenPrincipal,IdUserCreate,DateCreate,IdUserUpdate,DateUpdate,IdUserDelete,DateDelete,IsActive,IdUserCreateNavigation,IdUserDeleteNavigation,IdUserUpdateNavigation,Producto")] ImagenesProducto imagenesproducto)
    {
        if (imagenid != imagenesproducto.ImagenId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(imagenesproducto);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ImagenesProductoExists(imagenesproducto.ImagenId))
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
        return View(imagenesproducto);
    }

    // GET: IMAGENESPRODUCTOS/Delete/5
    public async Task<IActionResult> Delete(int? imagenid)
    {
        if (imagenid == null)
        {
            return NotFound();
        }

        var imagenesproducto = await _context.ImagenesProductos
            .FirstOrDefaultAsync(m => m.ImagenId == imagenid);
        if (imagenesproducto == null)
        {
            return NotFound();
        }

        return View(imagenesproducto);
    }

    // POST: IMAGENESPRODUCTOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? imagenid)
    {
        var imagenesproducto = await _context.ImagenesProductos.FindAsync(imagenid);
        if (imagenesproducto != null)
        {
            _context.ImagenesProductos.Remove(imagenesproducto);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ImagenesProductoExists(int? imagenid)
    {
        return _context.ImagenesProductos.Any(e => e.ImagenId == imagenid);
    }
}
