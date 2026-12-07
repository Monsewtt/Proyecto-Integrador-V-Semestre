
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using MuebleriaWebApp.Data;
using MuebleriaWebApp.Models;

namespace MuebleriaWebApp.Controllers
{
    public class CuentaController : Controller
    {
        private readonly TiendaMueblesContext _context;

        public CuentaController(TiendaMueblesContext context)
        {
            _context = context;
        }

        // Mostrar inicio de sesión
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Verificar contraseña SHA-256
        private bool VerificarContrasena(
            string contrasena,
            string hashGuardado)
        {
            using var sha256 = SHA256.Create();

            var bytes = Encoding.UTF8.GetBytes(contrasena);
            var hashCalculado = sha256.ComputeHash(bytes);

            var hashHexadecimal = Convert.ToHexString(hashCalculado);

            return string.Equals(
                hashHexadecimal,
                hashGuardado,
                StringComparison.OrdinalIgnoreCase
            );
        }

        // Procesar inicio de sesión
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            string nombreUsuario,
            string contrasena)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) ||
                string.IsNullOrWhiteSpace(contrasena))
            {
                ViewBag.Error = "Ingresa tu usuario y contraseña.";
                return View();
            }

            var usuario = await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u =>
                    u.NombreUsuario == nombreUsuario.Trim() &&
                    u.IsActive &&
                    u.Estado == "Activo");

            if (usuario == null)
            {
                ViewBag.Error = "Usuario o contraseña incorrectos.";
                return View();
            }

            // Comprobar contraseña
            bool contrasenaCorrecta = VerificarContrasena(
                contrasena,
                usuario.ContrasenaHash
            );

            if (!contrasenaCorrecta)
            {
                ViewBag.Error = "Usuario o contraseña incorrectos.";
                return View();
            }

            // Crear identidad del usuario
            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    usuario.UsuarioId.ToString()
                ),
                new Claim(
                    ClaimTypes.Name,
                    usuario.NombreUsuario
                ),
                new Claim(
                    ClaimTypes.Role,
                    usuario.Rol.Nombre
                )
            };

            var identidad = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identidad);

            // Crear sesión
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );

            // Actualizar último acceso
            usuario.UltimoAcceso = DateTime.Now;

            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Catalogo");
        }

        // Cerrar sesión
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction("Login");
        }

        // Acceso denegado
        [HttpGet]
        public IActionResult Denegado()
        {
            return View();
        }
    }
}
