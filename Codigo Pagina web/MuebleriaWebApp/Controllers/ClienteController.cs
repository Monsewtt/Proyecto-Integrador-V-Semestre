
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class ClienteController : Controller
{
    private readonly TiendaMueblesContext _context;

    public ClienteController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // GET: Cliente
    public async Task<IActionResult> Index()
    {
        var clientes = await _context.Clientes
            .Include(c => c.ClienteNavigation)
            .ToListAsync();

        return View(clientes);
    }

    // GET: Cliente/Details/5
    public async Task<IActionResult> Details(int? clienteid)
    {
        if (clienteid == null)
            return NotFound();

        var cliente = await _context.Clientes
            .Include(c => c.ClienteNavigation)
            .FirstOrDefaultAsync(c => c.ClienteId == clienteid);

        if (cliente == null)
            return NotFound();

        return View(cliente);
    }

    // GET: Cliente/Create
    public IActionResult Create()
    {
        var cliente = new Cliente
        {
            ClienteNavigation = new Persona(),
            Estado = "Activo",
            FechaRegistro = DateOnly.FromDateTime(DateTime.Today),
            IsActive = true
        };

        return View(cliente);
    }

    // POST: Cliente/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Cliente cliente)
    {
        // Valores administrados por el sistema.
        cliente.Estado = "Activo";
        cliente.FechaRegistro ??= DateOnly.FromDateTime(DateTime.Today);
        cliente.IsActive = true;
        ModelState.Remove(nameof(cliente.Estado));
        if (cliente.ClienteNavigation == null)
        {
            ModelState.AddModelError(
                "ClienteNavigation",
                "No se recibieron los datos personales del cliente."
            );
        }

        // Comprobar validaciones.
        if (!ModelState.IsValid)
        {
            var errores = ModelState
                .Where(x => x.Value != null && x.Value.Errors.Count > 0)
                .SelectMany(x => x.Value!.Errors.Select(e =>
                    $"{x.Key}: {e.ErrorMessage} {e.Exception?.Message}"
                ));

            ViewBag.Errores = errores.ToList();

            return View(cliente);
        }

        try
        {
            var persona = cliente.ClienteNavigation!;

            // Auditoría de Persona.
            persona.DateCreate = DateTimeOffset.Now;
            persona.IsActive = true;

            // Auditoría de Cliente.
            cliente.DateCreate = DateTimeOffset.Now;

            // Registrar persona y cliente relacionados.
            _context.Clientes.Add(cliente);

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "El cliente fue registrado correctamente.";

            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex)
        {
            ModelState.AddModelError(
                "",
                "Error al guardar en la base de datos: " +
                ex.GetBaseException().Message
            );

            return View(cliente);
        }
    }

    // GET: Cliente/Edit/5
    public async Task<IActionResult> Edit(int? clienteid)
    {
        if (clienteid == null)
            return NotFound();

        var cliente = await _context.Clientes
            .Include(c => c.ClienteNavigation)
            .FirstOrDefaultAsync(c => c.ClienteId == clienteid);

        if (cliente == null)
            return NotFound();

        return View(cliente);
    }

    // POST: Cliente/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? clienteid,
        Cliente cliente)
    {
        if (clienteid != cliente.ClienteId)
            return NotFound();

        if (!ModelState.IsValid)
            return View(cliente);

        try
        {
            var existente = await _context.Clientes
                .Include(c => c.ClienteNavigation)
                .FirstOrDefaultAsync(c => c.ClienteId == clienteid);

            if (existente == null)
                return NotFound();

            // Actualizar datos del cliente.
            existente.TipoCliente = cliente.TipoCliente;
            existente.Rfc = cliente.Rfc;
            existente.Estado = cliente.Estado;
            existente.IsActive = cliente.IsActive;
            existente.DateUpdate = DateTimeOffset.Now;

            // Actualizar datos personales.
            if (existente.ClienteNavigation != null &&
                cliente.ClienteNavigation != null)
            {
                existente.ClienteNavigation.Nombre =
                    cliente.ClienteNavigation.Nombre;

                existente.ClienteNavigation.ApellidoPaterno =
                    cliente.ClienteNavigation.ApellidoPaterno;

                existente.ClienteNavigation.ApellidoMaterno =
                    cliente.ClienteNavigation.ApellidoMaterno;

                existente.ClienteNavigation.Telefono =
                    cliente.ClienteNavigation.Telefono;

                existente.ClienteNavigation.Correo =
                    cliente.ClienteNavigation.Correo;

                existente.ClienteNavigation.FechaNacimiento =
                    cliente.ClienteNavigation.FechaNacimiento;

                existente.ClienteNavigation.DateUpdate =
                    DateTimeOffset.Now;
            }

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Cliente actualizado correctamente.";

            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ClienteExists(clienteid))
                return NotFound();

            throw;
        }
    }

    // POST: Cliente/CambiarEstado
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int clienteid)
    {
        var cliente = await _context.Clientes
            .FirstOrDefaultAsync(c => c.ClienteId == clienteid);

        if (cliente == null)
            return NotFound();

        cliente.IsActive = !cliente.IsActive;
        cliente.DateUpdate = DateTimeOffset.Now;

        await _context.SaveChangesAsync();

        TempData["Mensaje"] = cliente.IsActive
            ? "El cliente fue activado correctamente."
            : "El cliente fue desactivado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // GET: Cliente/Delete/5
    public async Task<IActionResult> Delete(int? clienteid)
    {
        if (clienteid == null)
            return NotFound();

        var cliente = await _context.Clientes
            .Include(c => c.ClienteNavigation)
            .FirstOrDefaultAsync(c => c.ClienteId == clienteid);

        if (cliente == null)
            return NotFound();

        return View(cliente);
    }

    // POST: Cliente/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int clienteid)
    {
        var cliente = await _context.Clientes
            .FirstOrDefaultAsync(c => c.ClienteId == clienteid);

        if (cliente != null)
        {
            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    // Verificar existencia.
    private bool ClienteExists(int? clienteid)
    {
        return _context.Clientes.Any(c => c.ClienteId == clienteid);
    }
}
