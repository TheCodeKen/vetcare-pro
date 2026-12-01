using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCarePro.Services;

namespace VetCarePro.Controllers
{
    // El tarifario es público: se puede consultar sin iniciar sesión.
    [AllowAnonymous]
    public class ServicioController : Controller
    {
        private readonly ServicioService _servicio;

        public ServicioController(ServicioService servicio)
        {
            _servicio = servicio;
        }

        public IActionResult Index()
        {
            return View(_servicio.Listar());
        }
    }
}
