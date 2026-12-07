
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor.TagHelpers;
using Microsoft.Extensions.FileProviders;
using MuebleriaWebApp.Services;
using System.IO;

namespace MuebleriaWebApp.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class DatabaseProviderController : Controller
    {
        private readonly DatabaseProviderService _databaseProvider;
        private readonly IRazorViewEngine _viewEngine;
        private readonly ITempDataProvider _tempDataProvider;

        public DatabaseProviderController(
            DatabaseProviderService databaseProvider,
            IRazorViewEngine viewEngine,
            ITempDataProvider tempDataProvider)
        {
            _databaseProvider = databaseProvider;
            _viewEngine = viewEngine;
            _tempDataProvider = tempDataProvider;
        }

        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.CurrentProvider = _databaseProvider.CurrentProvider;

            return View("~/Views/NewFolder1/DatabaseProvider.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangeProvider(string provider)
        {
            try
            {
                _databaseProvider.SetProvider(provider);

                TempData["Mensaje"] =
                    "El motor de base de datos se cambió correctamente.";
            }
            catch (ArgumentException)
            {
                TempData["Error"] =
                    "El proveedor seleccionado no es válido.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
