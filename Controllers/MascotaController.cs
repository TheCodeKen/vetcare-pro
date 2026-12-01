using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCarePro.Models;
using VetCarePro.Services;

namespace VetCarePro.Controllers
{
    [Authorize(Roles = "Dueno")]
    public class MascotaController : Controller
    {
        private readonly MascotaService _mascota;

        public MascotaController(MascotaService mascota)
        {
            _mascota = mascota;
        }

        private bool TryGetIdDueno(out int idDueno)
        {
            idDueno = 0;

            string? idStr = HttpContext.Session.GetString("IdDueno");
            if (string.IsNullOrEmpty(idStr))
            {
                return false;
            }

            return int.TryParse(idStr, out idDueno);
        }

        public IActionResult ListadoMascota(string? nombre)
        {
            if (!TryGetIdDueno(out int idDueno))
            {
                return RedirectToAction("Login", "Login");
            }

            var lista = _mascota.ListadoMascotaPorDueno(idDueno);

            if (!string.IsNullOrWhiteSpace(nombre))
            {
                lista = lista
                    .Where(m => m.nombre != null &&
                                m.nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (lista == null || !lista.Any())
            {
                TempData["Mensaje"] = "No tiene mascotas a cargo.";
                return View(new List<Mascota>());
            }

            return View(lista);
        }

        [HttpGet]
        public IActionResult AgregarMascota()
        {
            if (!TryGetIdDueno(out _))
            {
                return RedirectToAction("Login", "Login");
            }

            return View(new Mascota());
        }

        [HttpPost]
        public IActionResult AgregarMascota(Mascota objeto)
        {
            if (!TryGetIdDueno(out int idDueno))
            {
                return RedirectToAction("Login", "Login");
            }

            if (!ModelState.IsValid)
            {
                return View(objeto);
            }

            objeto.iddueno = idDueno;

            string mensaje = _mascota.AgregarMascota(objeto);
            if (!mensaje.Contains("correctamente", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("", mensaje);
                return View(objeto);
            }

            TempData["Mensaje"] = mensaje;
            return RedirectToAction("ListadoMascota");
        }

        [HttpGet]
        public IActionResult EditarMascota(int id)
        {
            if (!TryGetIdDueno(out int idDueno))
            {
                return RedirectToAction("Login", "Login");
            }

            var mascota = _mascota.BuscarMascota(id);

            if (mascota == null || mascota.iddueno != idDueno)
            {
                return RedirectToAction("ListadoMascota");
            }

            return View(mascota);
        }

        [HttpPost]
        public IActionResult EditarMascota(Mascota objeto)
        {
            if (!TryGetIdDueno(out int idDueno))
            {
                return RedirectToAction("Login", "Login");
            }

            if (!ModelState.IsValid)
            {
                return View(objeto);
            }

            var mascotaExistente = _mascota.BuscarMascota(objeto.idmascota);

            if (mascotaExistente == null || mascotaExistente.iddueno != idDueno)
            {
                return RedirectToAction("ListadoMascota");
            }

            objeto.iddueno = idDueno;

            string mensaje = _mascota.ActualizarMascota(objeto);

            if (!mensaje.Contains("correctamente", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("", mensaje);
                return View(objeto);
            }

            TempData["Mensaje"] = mensaje;
            return RedirectToAction("ListadoMascota");
        }

        [HttpGet]
        public IActionResult EliminarMascota(int id)
        {
            if (!TryGetIdDueno(out int idDueno))
            {
                return RedirectToAction("Login", "Login");
            }

            var mascota = _mascota.BuscarMascota(id);

            if (mascota == null || mascota.iddueno != idDueno)
            {
                return RedirectToAction("ListadoMascota");
            }

            return View(mascota);
        }

        [HttpPost]
        public IActionResult EliminarMascotaConfirmado(int id)
        {
            if (!TryGetIdDueno(out int idDueno))
            {
                return RedirectToAction("Login", "Login");
            }

            var mascota = _mascota.BuscarMascota(id);

            if (mascota == null || mascota.iddueno != idDueno)
            {
                return RedirectToAction("ListadoMascota");
            }

            TempData["Mensaje"] = _mascota.EliminarMascota(id, idDueno);
            return RedirectToAction("ListadoMascota");
        }
    }
}