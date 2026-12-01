using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using VetCarePro.Constants;
using VetCarePro.Models;
using VetCarePro.Repository;
using VetCarePro.Services;
using VetCarePro.ViewsModel;

namespace VetCarePro.Controllers
{
    public class LoginController : Controller
    {
        DuenoService _dueno;
        VeterinarioService _veterinario;
        UsuarioService _usuario;

        public LoginController(DuenoService dueno, VeterinarioService veterinario, UsuarioService usuario)
        {
            _dueno = dueno;
            _veterinario = veterinario;
            _usuario = usuario;
        }

        //front login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        //post login
        //post login
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            Usuario usuario = _usuario.Login(email, password);

            if (usuario == null)
            {
                ViewBag.Error = "Credenciales incorrectas";
                return View();
            }

            var rol = usuario.idrol == Roles.VETERINARIO ? "Veterinario" : "Dueno";
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, usuario.idusuario.ToString()),
                new(ClaimTypes.Name, usuario.email ?? string.Empty),
                new(ClaimTypes.Role, rol)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
            HttpContext.Session.SetString("IdRol", usuario.idrol.ToString());

            if (usuario.idrol == Roles.DUENO)
            {
                Dueno dueno = _dueno.BuscarDuenoId(usuario.idusuario);
                HttpContext.Session.SetString("IdDueno", dueno.idueno.ToString());
                HttpContext.Session.SetString("NombreUsuario", $"{dueno.nombre} {dueno.apellido}");

                return RedirectToAction("Index", "Dueno");
            }
            else if (usuario.idrol == Roles.VETERINARIO)
            {
                Veterinario veterinario = _veterinario.BuscarVeterinarioId(usuario.idusuario);
                HttpContext.Session.SetString("IdVeterinario", veterinario.idveterinario.ToString());
                HttpContext.Session.SetString("NombreUsuario", $"{veterinario.nombre} {veterinario.apellido}");

                return RedirectToAction("Index", "Veterinario");
            }
            else
            {
                return RedirectToAction("Login");
            }
        }

        public IActionResult CrearCuenta()
        {
            return View(new DuenoViewModel());
        }

        [HttpPost]
        public IActionResult CrearCuenta(DuenoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string msg = _dueno.RegistrarDueno(model);
            if (msg.Contains("Se ha registrado", StringComparison.OrdinalIgnoreCase) || msg.Contains("registrado correctamente", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Mensaje"] = "Cuenta creada. Ya puedes iniciar sesión.";
                return RedirectToAction("Login");
            }
            ModelState.AddModelError("", msg);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Salir()
        {
            // 1. Si usas Cookies de Autenticación (lo más recomendado en .NET Core):
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // 2. Si en tus clases te enseñaron a usar Variables de Sesión (Session["usuario"]), usa esto:
            HttpContext.Session.Clear();

            // 3. Redirige a la vista Login que está dentro del controlador Login
            return RedirectToAction("Login", "Login");
        }
    }


}
