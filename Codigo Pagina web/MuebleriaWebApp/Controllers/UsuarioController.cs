
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using MuebleriaWebApp.Data;
using MuebleriaWebApp.Models;

namespace MuebleriaWebApp.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class UsuarioController : Controller
    {
        private readonly TiendaMueblesContext _context;

        public UsuarioController(TiendaMueblesContext context)
        {
            _context = context;
        }

        private int? UsuarioActualId()
        {
            var id = User.FindFirstValue(ClaimTypes.NameIdentifier);

            return int.TryParse(id, out int resultado)
                ? resultado
                : null;
        }

        private string GenerarHash(string contrasena)
        {
            using var sha256 = SHA256.Create();

            byte[] bytes = Encoding.UTF8.GetBytes(contrasena);
            byte[] hash = sha256.ComputeHash(bytes);

            return Convert.ToHexString(hash);
        }

        private async Task CargarEmpleados()
        {
            var empleados = await _context.Empleados
                .Include(e => e.EmpleadoNavigation)
                .Where(e =>
                    e.IsActive &&
                    e.Estado == "Activo" &&
                    e.Usuario == null)
                .ToListAsync();

            ViewBag.Empleados = new SelectList(
                empleados.Select(e => new
                {
                    e.EmpleadoId,
                    NombreCompleto =
                        e.EmpleadoNavigation.Nombre + " " +
                        e.EmpleadoNavigation.ApellidoPaterno + " " +
                        (e.EmpleadoNavigation.ApellidoMaterno ?? "")
                }),
                "EmpleadoId",
                "NombreCompleto"
            );
        }

        private async Task CargarRoles(int? seleccionado = null)
        {
            var roles = await _context.Roles
                .Where(r => r.IsActive)
                .OrderBy(r => r.Nombre)
                .ToListAsync();

            ViewBag.Roles = new SelectList(
                roles,
                "RolId",
                "Nombre",
                seleccionado
            );
        }

        // LISTADO
        public async Task<IActionResult> Index()
        {
            var usuarios = await _context.Usuarios
                .Include(u => u.Rol)
                .Include(u => u.Empleado)
                    .ThenInclude(e => e.EmpleadoNavigation)
                .OrderBy(u => u.NombreUsuario)
                .ToListAsync();

            return View(usuarios);
        }

        // CREAR - GET
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await CargarEmpleados();

            return View();
        }

        // CREAR - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            int empleadoId,
            string nombreUsuario,
            string contrasena)
        {
            await CargarEmpleados();

            if (string.IsNullOrWhiteSpace(nombreUsuario) ||
                string.IsNullOrWhiteSpace(contrasena))
            {
                ViewBag.Error = "Completa todos los campos.";
                return View();
            }

            nombreUsuario = nombreUsuario.Trim();

            if (nombreUsuario.Length > 50)
            {
                ViewBag.Error =
                    "El usuario no puede superar 50 caracteres.";

                return View();
            }

            if (contrasena.Length < 8)
            {
                ViewBag.Error =
                    "La contraseña debe tener al menos 8 caracteres.";

                return View();
            }

            bool existe = await _context.Usuarios
                .AnyAsync(u => u.NombreUsuario == nombreUsuario);

            if (existe)
            {
                ViewBag.Error =
                    "Ese nombre de usuario ya está registrado.";

                return View();
            }

            var empleado = await _context.Empleados
                .FirstOrDefaultAsync(e =>
                    e.EmpleadoId == empleadoId &&
                    e.IsActive &&
                    e.Estado == "Activo" &&
                    e.Usuario == null);

            if (empleado == null)
            {
                ViewBag.Error =
                    "Selecciona un empleado disponible.";

                return View();
            }

            // ASIGNAR AUTOMÁTICAMENTE EL ROL VENDEDOR
            var rolVendedor = await _context.Roles
                .FirstOrDefaultAsync(r =>
                    r.Nombre == "Vendedor" &&
                    r.IsActive);

            if (rolVendedor == null)
            {
                ViewBag.Error =
                    "No existe un rol activo llamado 'Vendedor'. " +
                    "Verifica que esté registrado en la tabla Roles.";

                return View();
            }

            var nuevoUsuario = new Usuario
            {
                EmpleadoId = empleadoId,
                RolId = rolVendedor.RolId,
                NombreUsuario = nombreUsuario,
                ContrasenaHash = GenerarHash(contrasena),
                FechaCreacion = DateTime.Now,
                Estado = "Activo",
                DateCreate = DateTimeOffset.Now,
                IdUserCreate = UsuarioActualId(),
                IsActive = true
            };

            _context.Usuarios.Add(nuevoUsuario);

            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "Usuario creado correctamente con el rol Vendedor.";

            return RedirectToAction(nameof(Index));
        }

        // EDITAR - GET
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.Rol)
                .Include(u => u.Empleado)
                    .ThenInclude(e => e.EmpleadoNavigation)
                .FirstOrDefaultAsync(u => u.UsuarioId == id);

            if (usuario == null)
                return NotFound();

            await CargarRoles(usuario.RolId);

            return View(usuario);
        }

        // EDITAR - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            string nombreUsuario,
            int rolId,
            string estado)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.UsuarioId == id);

            if (usuario == null)
                return NotFound();

            await CargarRoles(rolId);

            if (string.IsNullOrWhiteSpace(nombreUsuario))
            {
                ViewBag.Error = "Ingresa un nombre de usuario.";
                return View(usuario);
            }

            nombreUsuario = nombreUsuario.Trim();

            if (nombreUsuario.Length > 50)
            {
                ViewBag.Error =
                    "El usuario no puede superar 50 caracteres.";

                return View(usuario);
            }

            bool duplicado = await _context.Usuarios.AnyAsync(u =>
                u.NombreUsuario == nombreUsuario &&
                u.UsuarioId != id);

            if (duplicado)
            {
                ViewBag.Error =
                    "Ese nombre de usuario ya existe.";

                return View(usuario);
            }

            var rol = await _context.Roles
                .FirstOrDefaultAsync(r =>
                    r.RolId == rolId &&
                    r.IsActive);

            if (rol == null)
            {
                ViewBag.Error =
                    "Selecciona un rol válido.";

                return View(usuario);
            }

            if (estado != "Activo" && estado != "Inactivo")
            {
                ViewBag.Error =
                    "Selecciona un estado válido.";

                return View(usuario);
            }

            // Evitar que el administrador se quite su propio acceso.
            if (usuario.UsuarioId == UsuarioActualId())
            {
                if (rol.Nombre != "Administrador" ||
                    estado != "Activo")
                {
                    ViewBag.Error =
                        "No puedes quitarte el rol de Administrador " +
                        "ni desactivar tu propia cuenta.";

                    return View(usuario);
                }
            }

            // Proteger al último administrador activo.
            if (usuario.Rol?.Nombre == "Administrador" &&
                (rol.Nombre != "Administrador" ||
                 estado != "Activo"))
            {
                int administradoresActivos = await _context.Usuarios
                    .CountAsync(u =>
                        u.IsActive &&
                        u.Estado == "Activo" &&
                        u.Rol.Nombre == "Administrador");

                if (administradoresActivos <= 1)
                {
                    ViewBag.Error =
                        "No puedes quitar o desactivar al último " +
                        "administrador activo.";

                    return View(usuario);
                }
            }

            usuario.NombreUsuario = nombreUsuario;
            usuario.RolId = rolId;
            usuario.Estado = estado;
            usuario.IsActive = estado == "Activo";
            usuario.IdUserUpdate = UsuarioActualId();
            usuario.DateUpdate = DateTimeOffset.Now;

            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "Usuario actualizado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        // DETALLES
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.Rol)
                .Include(u => u.Empleado)
                    .ThenInclude(e => e.EmpleadoNavigation)
                .FirstOrDefaultAsync(u => u.UsuarioId == id);

            if (usuario == null)
                return NotFound();

            return View(usuario);
        }

        // DESACTIVAR - GET
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.Rol)
                .Include(u => u.Empleado)
                    .ThenInclude(e => e.EmpleadoNavigation)
                .FirstOrDefaultAsync(u => u.UsuarioId == id);

            if (usuario == null)
                return NotFound();

            return View(usuario);
        }

        // DESACTIVAR - POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.UsuarioId == id);

            if (usuario == null)
                return NotFound();

            if (usuario.UsuarioId == UsuarioActualId())
            {
                TempData["Error"] =
                    "No puedes desactivar tu propia cuenta.";

                return RedirectToAction(nameof(Index));
            }

            // Proteger al último administrador activo.
            if (usuario.Rol?.Nombre == "Administrador" &&
                usuario.IsActive &&
                usuario.Estado == "Activo")
            {
                int administradoresActivos = await _context.Usuarios
                    .CountAsync(u =>
                        u.IsActive &&
                        u.Estado == "Activo" &&
                        u.Rol.Nombre == "Administrador");

                if (administradoresActivos <= 1)
                {
                    TempData["Error"] =
                        "No puedes desactivar al último administrador activo.";

                    return RedirectToAction(nameof(Index));
                }
            }

            usuario.IsActive = false;
            usuario.Estado = "Inactivo";
            usuario.IdUserDelete = UsuarioActualId();
            usuario.DateDelete = DateTimeOffset.Now;

            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "Usuario desactivado correctamente.";

            return RedirectToAction(nameof(Index));
        }
    }
}
