
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MuebleriaWebApp.Data;
using MuebleriaWebApp.Models;
using MuebleriaWebApp.ViewModels;

namespace MuebleriaWebApp.Controllers
{
    [AllowAnonymous]
    public class RegistroClienteController : Controller
    {
        private readonly TiendaMueblesContext _context;
        private readonly IPasswordHasher<CuentaCliente> _passwordHasher;

        public RegistroClienteController(
            TiendaMueblesContext context,
            IPasswordHasher<CuentaCliente> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        [HttpGet]
        public IActionResult Registro()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(
            RegistroClienteViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            var correoNormalizado = modelo.Correo.Trim().ToUpper();

            // Comprobar que el correo no esté registrado
            bool correoExiste = await _context.Personas.AnyAsync(
                p => p.Correo != null &&
                     p.Correo.ToUpper() == correoNormalizado
            );

            if (correoExiste)
            {
                ModelState.AddModelError(
                    "Correo",
                    "Este correo ya está registrado."
                );

                return View(modelo);
            }

            await using var transaccion =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Crear Persona
                var persona = new Persona
                {
                    Nombre = modelo.Nombre.Trim(),
                    ApellidoPaterno = modelo.ApellidoPaterno.Trim(),
                    ApellidoMaterno = modelo.ApellidoMaterno?.Trim(),
                    Telefono = modelo.Telefono?.Trim(),
                    Correo = modelo.Correo.Trim(),
                    FechaRegistro = DateTime.Now,
                    DateCreate = DateTimeOffset.Now,
                    IsActive = true
                };

                _context.Personas.Add(persona);
                await _context.SaveChangesAsync();

                // 2. Crear Cliente usando el ID de Persona
                var cliente = new Cliente
                {
                    ClienteId = persona.PersonaId,
                    TipoCliente = "Particular",
                    FechaRegistro = DateOnly.FromDateTime(DateTime.Today),
                    Estado = "Activo",
                    DateCreate = DateTimeOffset.Now,
                    IsActive = true,
                    ClienteNavigation = persona
                };

                _context.Clientes.Add(cliente);
                await _context.SaveChangesAsync();

                // 3. Crear cuenta del cliente
                var cuenta = new CuentaCliente
                {
                    ClienteId = cliente.ClienteId,
                    ContrasenaHash = string.Empty,
                    FechaCreacion = DateTimeOffset.Now,
                    Estado = "Activo",
                    IsActive = true,
                    Cliente = cliente
                };

                cuenta.ContrasenaHash =
                    _passwordHasher.HashPassword(
                        cuenta,
                        modelo.Contrasena
                    );

                _context.CuentasClientes.Add(cuenta);
                await _context.SaveChangesAsync();

                // Confirmar las tres operaciones
                await transaccion.CommitAsync();

                TempData["RegistroExitoso"] =
                    "Tu cuenta se creó correctamente.";

                return RedirectToAction("Index", "Catalogo");
            }
            catch (Exception ex)
            {
                await transaccion.RollbackAsync();

                var error = ex.InnerException?.Message ?? ex.Message;

                ModelState.AddModelError(
                    "",
                    "Error al registrar: " + error
                );

                return View(modelo);
            }
        }
    }
}
