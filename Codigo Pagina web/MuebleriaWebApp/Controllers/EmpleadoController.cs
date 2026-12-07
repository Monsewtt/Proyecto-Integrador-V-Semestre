
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.Data;

public class EmpleadoController : Controller
{
    private readonly TiendaMueblesContext _context;

    public EmpleadoController(TiendaMueblesContext context)
    {
        _context = context;
    }

    // Cargar listas desplegables.
    private async Task CargarListas(int? sucursalId = null,
                                    int? departamentoId = null,
                                    int? puestoId = null)
    {
        ViewBag.SucursalId = new SelectList(
            await _context.Sucursales
                .OrderBy(s => s.Nombre)
                .ToListAsync(),
            "SucursalId",
            "Nombre",
            sucursalId
        );

        ViewBag.DepartamentoId = new SelectList(
            await _context.Departamentos
                .OrderBy(d => d.Nombre)
                .ToListAsync(),
            "DepartamentoId",
            "Nombre",
            departamentoId
        );

        ViewBag.PuestoId = new SelectList(
            await _context.Puestos
                .OrderBy(p => p.Nombre)
                .ToListAsync(),
            "PuestoId",
            "Nombre",
            puestoId
        );
    }

    // GET: Empleado
    public async Task<IActionResult> Index()
    {
        var empleados = await _context.Empleados
            .Include(e => e.EmpleadoNavigation)
            .Include(e => e.Sucursal)
            .Include(e => e.Departamento)
            .Include(e => e.Puesto)
            .ToListAsync();

        return View(empleados);
    }

    // GET: Empleado/Details/5
    public async Task<IActionResult> Details(int? empleadoid)
    {
        if (empleadoid == null)
            return NotFound();

        var empleado = await _context.Empleados
            .Include(e => e.EmpleadoNavigation)
                .ThenInclude(p => p.IdUserCreateNavigation)
            .Include(e => e.EmpleadoNavigation)
                .ThenInclude(p => p.IdUserUpdateNavigation)
            .Include(e => e.EmpleadoNavigation)
                .ThenInclude(p => p.IdUserDeleteNavigation)
            .Include(e => e.Sucursal)
            .Include(e => e.Departamento)
            .Include(e => e.Puesto)
            .Include(e => e.IdUserCreateNavigation)
            .Include(e => e.IdUserUpdateNavigation)
            .Include(e => e.IdUserDeleteNavigation)
            .FirstOrDefaultAsync(e => e.EmpleadoId == empleadoid);

        if (empleado == null)
            return NotFound();

        return View(empleado);
    }

    // GET: Empleado/Create
    public async Task<IActionResult> Create()
    {
        await CargarListas();

        var empleado = new Empleado
        {
            EmpleadoNavigation = new Persona(),
            FechaContratacion = DateOnly.FromDateTime(DateTime.Today),
            Estado = "Activo",
            IsActive = true
        };

        return View(empleado);
    }

    // POST: Empleado/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Empleado empleado)
    {
        // Valores administrados por el sistema.
        empleado.Estado = "Activo";
        empleado.IsActive = true;

        ModelState.Remove(nameof(empleado.Estado));
        ModelState.Remove(nameof(empleado.Sucursal));
        ModelState.Remove(nameof(empleado.Departamento));
        ModelState.Remove(nameof(empleado.Puesto));

        if (empleado.EmpleadoNavigation == null)
        {
            ModelState.AddModelError(
                "EmpleadoNavigation",
                "Debes proporcionar los datos personales del empleado."
            );
        }

        if (!ModelState.IsValid)
        {
            await CargarListas(
                empleado.SucursalId,
                empleado.DepartamentoId,
                empleado.PuestoId
            );

            return View(empleado);
        }

        try
        {
            var persona = empleado.EmpleadoNavigation!;

            persona.FechaRegistro = DateTime.Now;
            persona.DateCreate = DateTimeOffset.Now;
            persona.IsActive = true;

            empleado.DateCreate = DateTimeOffset.Now;

            // EF Core registra Persona y Empleado relacionados.
            _context.Empleados.Add(empleado);

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "El empleado fue registrado correctamente.";

            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex)
        {
            ModelState.AddModelError(
                "",
                "Error al guardar: " + ex.GetBaseException().Message
            );

            await CargarListas(
                empleado.SucursalId,
                empleado.DepartamentoId,
                empleado.PuestoId
            );

            return View(empleado);
        }
    }

    // GET: Empleado/Edit/5
    public async Task<IActionResult> Edit(int? empleadoid)
    {
        if (empleadoid == null)
            return NotFound();

        var empleado = await _context.Empleados
            .Include(e => e.EmpleadoNavigation)
            .FirstOrDefaultAsync(e => e.EmpleadoId == empleadoid);

        if (empleado == null)
            return NotFound();

        await CargarListas(
            empleado.SucursalId,
            empleado.DepartamentoId,
            empleado.PuestoId
        );

        return View(empleado);
    }

    // POST: Empleado/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? empleadoid,
        Empleado empleado)
    {
        if (empleadoid != empleado.EmpleadoId)
            return NotFound();

        ModelState.Remove(nameof(empleado.Sucursal));
        ModelState.Remove(nameof(empleado.Departamento));
        ModelState.Remove(nameof(empleado.Puesto));

        if (!ModelState.IsValid)
        {
            await CargarListas(
                empleado.SucursalId,
                empleado.DepartamentoId,
                empleado.PuestoId
            );

            return View(empleado);
        }

        try
        {
            var existente = await _context.Empleados
                .Include(e => e.EmpleadoNavigation)
                .FirstOrDefaultAsync(e => e.EmpleadoId == empleadoid);

            if (existente == null)
                return NotFound();

            // Actualizar información laboral.
            existente.SucursalId = empleado.SucursalId;
            existente.DepartamentoId = empleado.DepartamentoId;
            existente.PuestoId = empleado.PuestoId;
            existente.FechaContratacion = empleado.FechaContratacion;
            existente.Salario = empleado.Salario;
            existente.Estado = empleado.Estado;
            existente.IsActive = empleado.IsActive;
            existente.DateUpdate = DateTimeOffset.Now;

            // Actualizar información personal.
            if (existente.EmpleadoNavigation != null &&
                empleado.EmpleadoNavigation != null)
            {
                existente.EmpleadoNavigation.Nombre =
                    empleado.EmpleadoNavigation.Nombre;

                existente.EmpleadoNavigation.ApellidoPaterno =
                    empleado.EmpleadoNavigation.ApellidoPaterno;

                existente.EmpleadoNavigation.ApellidoMaterno =
                    empleado.EmpleadoNavigation.ApellidoMaterno;

                existente.EmpleadoNavigation.Telefono =
                    empleado.EmpleadoNavigation.Telefono;

                existente.EmpleadoNavigation.Correo =
                    empleado.EmpleadoNavigation.Correo;

                existente.EmpleadoNavigation.FechaNacimiento =
                    empleado.EmpleadoNavigation.FechaNacimiento;

                existente.EmpleadoNavigation.DateUpdate =
                    DateTimeOffset.Now;
            }

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Empleado actualizado correctamente.";

            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!EmpleadoExists(empleadoid))
                return NotFound();

            throw;
        }
        catch (DbUpdateException ex)
        {
            ModelState.AddModelError(
                "",
                "Error al actualizar: " + ex.GetBaseException().Message
            );

            await CargarListas(
                empleado.SucursalId,
                empleado.DepartamentoId,
                empleado.PuestoId
            );

            return View(empleado);
        }
    }

    // POST: Empleado/CambiarEstado
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int empleadoid)
    {
        var empleado = await _context.Empleados
            .Include(e => e.EmpleadoNavigation)
            .FirstOrDefaultAsync(e => e.EmpleadoId == empleadoid);

        if (empleado == null)
            return NotFound();

        empleado.IsActive = !empleado.IsActive;
        empleado.Estado = empleado.IsActive ? "Activo" : "Inactivo";
        empleado.DateUpdate = DateTimeOffset.Now;

        if (empleado.EmpleadoNavigation != null)
        {
            empleado.EmpleadoNavigation.IsActive = empleado.IsActive;
            empleado.EmpleadoNavigation.DateUpdate = DateTimeOffset.Now;
        }

        await _context.SaveChangesAsync();

        TempData["Mensaje"] = empleado.IsActive
            ? "El empleado fue activado correctamente."
            : "El empleado fue desactivado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // GET: Empleado/Delete/5
    public async Task<IActionResult> Delete(int? empleadoid)
    {
        if (empleadoid == null)
            return NotFound();

        var empleado = await _context.Empleados
            .Include(e => e.EmpleadoNavigation)
            .Include(e => e.Sucursal)
            .Include(e => e.Departamento)
            .Include(e => e.Puesto)
            .FirstOrDefaultAsync(e => e.EmpleadoId == empleadoid);

        if (empleado == null)
            return NotFound();

        return View(empleado);
    }

    // POST: Empleado/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int empleadoid)
    {
        var empleado = await _context.Empleados
            .Include(e => e.EmpleadoNavigation)
            .FirstOrDefaultAsync(e => e.EmpleadoId == empleadoid);

        if (empleado == null)
            return NotFound();

        // Eliminación lógica: conservar el historial.
        empleado.IsActive = false;
        empleado.Estado = "Inactivo";
        empleado.DateDelete = DateTimeOffset.Now;

        if (empleado.EmpleadoNavigation != null)
        {
            empleado.EmpleadoNavigation.IsActive = false;
            empleado.EmpleadoNavigation.DateDelete = DateTimeOffset.Now;
        }

        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "El empleado fue desactivado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // Verificar existencia.
    private bool EmpleadoExists(int? empleadoid)
    {
        return _context.Empleados.Any(e => e.EmpleadoId == empleadoid);
    }
}
