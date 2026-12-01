using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCarePro.Repository;
using VetCarePro.Services;

namespace VetCarePro.Controllers
{
    [Authorize(Roles = "Dueno")]
    public class DuenoController : Controller
    {
        DuenoService _dueno;

        public DuenoController(DuenoService dueno)
        {
            _dueno = dueno;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Informacion()
        {
            var idUsuarioStr = HttpContext.Session.GetString("IdDueno");
            if (!int.TryParse(idUsuarioStr, out int idDueno))
                return RedirectToAction("Login", "Login");

            return View(_dueno.ObtenerDuenoPorId(idDueno));

        }


        [HttpGet]
        public IActionResult ReservarCita()
        {
            ViewBag.FechaPorDefecto = DateTime.Now.ToString("yyyy-MM-dd");
            return View();
        }

    }
}
