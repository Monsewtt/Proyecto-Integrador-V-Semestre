
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using MuebleriaWebApp.Data;
using MuebleriaWebApp.Models;

namespace MuebleriaWebApp.Controllers
{
    [AllowAnonymous]
    public class AccesoClienteController : Controller
    {
        private readonly TiendaMueblesContext _context;
        private readonly IPasswordHasher<CuentaCliente> _passwordHasher;

        public AccesoClienteController(
            TiendaMueblesContext context,
            IPasswordHasher<CuentaCliente> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string correo, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(correo) ||
                string.IsNullOrWhiteSpace(contrasena))
            {
                ViewBag.Error = "Ingresa tu correo y contraseña.";
                return View();
            }

            var correoNormalizado = correo.Trim().ToUpper();

            var cuenta = await _context.CuentasClientes
                .Include(c => c.Cliente)
                .ThenInclude(c => c.ClienteNavigation)
                .FirstOrDefaultAsync(c =>
                    c.IsActive &&
                    c.Estado == "Activo" &&
                    c.Cliente.IsActive &&
                    c.Cliente.ClienteNavigation.Correo != null &&
                    c.Cliente.ClienteNavigation.Correo.ToUpper() == correoNormalizado);

            if (cuenta == null)
            {
                ViewBag.Error = "Correo o contraseña incorrectos.";
                return View();
            }

            var resultado = _passwordHasher.VerifyHashedPassword(
                cuenta,
                cuenta.ContrasenaHash,
                contrasena
            );

            if (resultado == PasswordVerificationResult.Failed)
            {
                ViewBag.Error = "Correo o contraseña incorrectos.";
                return View();
            }

            if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
            {
                cuenta.ContrasenaHash =
                    _passwordHasher.HashPassword(cuenta, contrasena);
            }

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    cuenta.ClienteId.ToString()
                ),
                new Claim(
                    ClaimTypes.Name,
                    cuenta.Cliente.ClienteNavigation.Correo!
                ),
                new Claim(ClaimTypes.Role, "Cliente")
            };

            var identidad = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identidad);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );

            cuenta.UltimoAcceso = DateTimeOffset.Now;
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Catalogo");
        }
    }
}
