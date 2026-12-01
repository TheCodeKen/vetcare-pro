using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCarePro.Models;
using VetCarePro.Services;

namespace VetCarePro.Controllers
{
    [Authorize]
    public class HistorialController : Controller
    {
        HistorialService _historialService;
        CitaService _cita;

        public HistorialController(HistorialService historialService, CitaService cita)
        {
            _historialService = historialService;
            _cita = cita;
        }

        [HttpGet]
        [Authorize(Roles = "Veterinario")]
        public IActionResult CrearHistorial(int idCita)
        {
            if (!int.TryParse(HttpContext.Session.GetString("IdVeterinario"), out var veterinario)
                || _cita.ObtenerMascotaDeCitaAsignada(idCita, veterinario) is null)
                return Forbid();

            HistorialMedico model = _historialService.ObtenerInfoInicial(idCita);

            if (model == null)
            {
                TempData["MensajeError"] = "Cita o Mascota no encontradas.";
                return RedirectToAction("MisCitas", "Cita");
            }

            model.IdCita = idCita;
            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Veterinario")]
        public IActionResult CrearHistorial(HistorialMedico model)
        {
            if (!int.TryParse(HttpContext.Session.GetString("IdVeterinario"), out var veterinario)
                || _cita.ObtenerMascotaDeCitaAsignada(model.IdCita, veterinario) is not int mascota)
                return Forbid();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.IdMascota = mascota;
            model.IdVeterinario = veterinario;
            int resultado = _historialService.RegistrarAtencionMedica(model);

            if (resultado > 0)
            {
                TempData["MensajeExito"] = "Registro y atencion médica registrada con éxito.";
                return RedirectToAction("MisCitas", "Cita");
            }
            else
            {
                ModelState.AddModelError("", "Error al registrar la atención médica. Intente nuevamente.");
                return View(model);
            }

        }

        [Authorize(Roles = "Veterinario")]
        public IActionResult ListarHistorial()
        {
            string idVetStr = HttpContext.Session.GetString("IdVeterinario");

            if (string.IsNullOrEmpty(idVetStr))
            {
                return RedirectToAction("Login", "Login");
            }

            int idVeterinario = int.Parse(idVetStr);

            var modelo = _historialService.ListarHistorialesPorVeterinario(idVeterinario);

            return View(modelo);
        }

        [Authorize(Roles = "Dueno")]
        public IActionResult VerMiHistorial(int idCita)
        {
            if (!int.TryParse(HttpContext.Session.GetString("IdDueno"), out int idDueno))
                return RedirectToAction("Login", "Login");
            if (_cita.ObtenerCita(idCita, idDueno) == null) return Forbid();
            var historial = _historialService.ObtenerHistorialPorCita(idCita);

            if (!historial.Any())
                ViewBag.Mensaje = "Esta cita aún no tiene historial médico.";

            return View(historial);
        }
    }
}
