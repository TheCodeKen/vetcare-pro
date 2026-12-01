using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCarePro.Repository;
using VetCarePro.Services;
using VetCarePro.ViewsModel;

namespace VetCarePro.Controllers
{
    [Authorize(Roles = "Veterinario")]
    public class VeterinarioController : Controller
    {
        VeterinarioService _veterinario;

        public VeterinarioController(VeterinarioService veterinario)
        {
            _veterinario = veterinario;
        }

        public IActionResult Index()
        {
            string idVetStr = HttpContext.Session.GetString("IdVeterinario");
            if (string.IsNullOrEmpty(idVetStr))
            {
                return RedirectToAction("Login", "Login");
            }

            int idVeterinario = int.Parse(idVetStr);

            var resumen = _veterinario.ObtenerResumen(idVeterinario);

            ViewBag.CitasHoy = resumen.CitasHoy;
            ViewBag.CitasPendientes = resumen.CitasPendientes;
            ViewBag.CitasAtendidas = resumen.CitasAtendidas;
            return View();
        }

        public IActionResult AgregarVeterinario()
        {
            return View(new VeterinarioViewModel());
        }

        [HttpPost]
        public IActionResult AgregarVeterinario(VeterinarioViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string resultado = _veterinario.AgregarVeterinario(model);

            if (resultado.Contains("Se ha registrado"))
            {
                TempData["MensajeExito"] = "El veterinario y su cuenta de acceso han sido creados.";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "No se pudo completar el registro: " + resultado);
            return View(model);
        }

    }
}
