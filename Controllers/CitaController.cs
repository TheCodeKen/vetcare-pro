using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetCarePro.Constants;
using VetCarePro.Models;
using VetCarePro.Services;
using VetCarePro.ViewsModel;

namespace VetCarePro.Controllers
{
    [Authorize]
    public class CitaController : Controller
    {
        CitaService _cita;
        MascotaService _mascota;
        EstadoCitaService _estadoCitaService;
        private readonly ILogger<CitaController> _logger;

        public CitaController(CitaService cita, MascotaService mascota, EstadoCitaService estadoCitaService, ILogger<CitaController> logger)
        {
            _cita = cita;
            _mascota = mascota;
            _estadoCitaService = estadoCitaService;
            _logger = logger;
        }

        //primer paso, seleccionar un horario de las agendas, esto nos muestra una vista de los veterinarios disponibles a esa fecha y su horario.
        [HttpGet]
        [Authorize(Roles = "Dueno")]
        public IActionResult BuscarDisponibilidad(DateOnly fecha)
        {
            var hoy = DateOnly.FromDateTime(DateTime.Today);


            if (fecha < hoy)
            {
                return View(new List<AgendaDisponibilidadViewModel>());
            }

            ViewBag.FechaSeleccionada = fecha.ToString("yyyy-MM-dd");
            return View(_cita.ConsultarDisponibilidad(fecha));
        }

        //segundo paso, ingresar una hora especifica para la cita, esto nos muestra una vista para ingresar un hora, que luego el sistema ajusta.
        [HttpGet]
        [Authorize(Roles = "Dueno")]
        public IActionResult SeleccionarHora(int idAgenda, DateOnly fecha)
        {
            //buscamos la agenda
            var agenda = _cita.ObtenerAgendaPorId(idAgenda);

            if (agenda == null)
            {
                TempData["Error"] = "La agenda seleccionada ya no existe.";
                return RedirectToAction("ReservarCita", "Dueno");
            }

            var vm = new SeleccionarHoraViewModel
            {
                IdAgenda = agenda.IdAgenda,
                FechaCita = fecha,
                HoraInicio = agenda.HoraInicio,
                HoraFin = agenda.HoraFin,
                DuracionCitaMin = HoraCita.DURACION
            };

            return View(vm);
        }

        //tercer paso, procesamos los datos, esto no es una vista - solo procesa todo y redirecciona hacia la vista ConfimarCita.
        
        [HttpPost]
        [Authorize(Roles = "Dueno")]
        public IActionResult SeleccionarHora(SeleccionarHoraViewModel vm)
        {
            var horaSugerida = _cita.ObtenerHoraSugerida(vm.IdAgenda, vm.FechaCita, vm.HoraDeseada!, vm.DuracionCitaMin);

            if (horaSugerida == null)
            {
                TempData["Error"] = "No hay horarios disponibles para esta agenda.";
                return RedirectToAction("SeleccionarHora", new { idAgenda = vm.IdAgenda, fecha = vm.FechaCita });
            }

            if (!int.TryParse(HttpContext.Session.GetString("IdDueno"), out int idDueno))
                return RedirectToAction("Login", "Login");

            TempData["HoraSugerida"] = horaSugerida.Value.ToString(@"hh\:mm");
            TempData["IdAgenda"] = vm.IdAgenda;
            TempData["FechaCita"] = vm.FechaCita.ToString("yyyy-MM-dd");
            TempData["IdDueno"] = idDueno;

            return RedirectToAction("ConfirmarCita");
        }

        //cuarto paso, vista para confirmar la cita, selecionar mascota y motivo de cita
        [HttpGet]
        [Authorize(Roles = "Dueno")]
        public IActionResult ConfirmarCita()
        {
            if (TempData["HoraSugerida"] == null ||
                TempData["IdAgenda"] == null ||
                TempData["FechaCita"] == null)
            {
                return RedirectToAction("ReservarCita", "Dueno");
            }

            if (!int.TryParse(HttpContext.Session.GetString("IdDueno"), out int idDueno))
                return RedirectToAction("Login", "Login");

            // Obtener mascotas del dueño
            var mascotas = _mascota.ListadoMascotaPorDueno(idDueno);

            // Pasar datos a la vista mediante ViewBag
            ViewBag.Mascotas = mascotas;
            ViewBag.HoraSugerida = TempData["HoraSugerida"].ToString();
            ViewBag.IdAgenda = Convert.ToInt32(TempData["IdAgenda"]);
            ViewBag.FechaCita = TempData["FechaCita"].ToString();

            return View();
        }

        //quinto paso, procesar todo y insertar la reserva de la cita
        [HttpPost]
        [Authorize(Roles = "Dueno")]
        public IActionResult ConfirmarCita(RegistrarCitaViewModel vm)
        {
            if (!int.TryParse(HttpContext.Session.GetString("IdDueno"), out int idDueno))
                return RedirectToAction("Login", "Login");
            var idCita = _cita.RegistrarCita(vm, idDueno);

            //pasamos datos de confirmacion a mostrar
            TempData["FechaCita"] = vm.FechaCita.ToString("yyyy-MM-dd");
            TempData["HoraCita"] = vm.HoraCita.ToString(@"hh\:mm");
            TempData["Motivo"] = vm.Motivo;


            if (idCita <= 0)
            {
                var mensajes = new Dictionary<int, string>
                {
                    {50002, "La fecha u hora ya pasó."}, {50003, "La fecha no corresponde al día de la agenda."},
                    {50004, "La hora está fuera del horario del veterinario."}, {50005, "La mascota no es suya."},
                    {50006, "Esa hora ya está ocupada."}, {50007, "No hay cupo para esa fecha."}
                };
                TempData["Error"] = mensajes.GetValueOrDefault(-idCita, "No se pudo registrar la cita.");
                TempData["Exito"] = false;
            }
            else
            {
                TempData["Exito"] = true;
            }

            return RedirectToAction("CitaRegistrada");
        }


        //sexto paso, una vez procesado y todo correcto o si hay error, vista final de confirmacion
        [HttpGet]
        [Authorize(Roles = "Dueno")]
        public IActionResult CitaRegistrada()
        {
            //si no hay datos mandamos a reservar
            if (TempData["FechaCita"] == null || TempData["HoraCita"] == null)
            {
                return RedirectToAction("ReservarCita", "Dueno");
            }

            //convertimos a string para mostrar
            var fechaStr = TempData["FechaCita"]!.ToString()!;
            var horaStr = TempData["HoraCita"]!.ToString()!;

            DateOnly.TryParse(fechaStr, out var fechaCita);
            TimeSpan.TryParse(horaStr, out var horaCita);

            //pasamos a la vista
            ViewBag.FechaCita = fechaCita;
            ViewBag.HoraCita = horaCita;
            ViewBag.Motivo = TempData["Motivo"]?.ToString();
            ViewBag.Exito = TempData["Exito"] as bool? ?? false;
            ViewBag.Error = TempData["Error"]?.ToString();

            return View();
        }

        [HttpGet]
        [Authorize(Roles = "Dueno")]
        public IActionResult MisCitasDueno()
        {
            var idStr = HttpContext.Session.GetString("IdDueno");
            if (!int.TryParse(idStr, out int idDueno))
                return RedirectToAction("Login", "Login");

            return View(_cita.MisCitas(idDueno));
        }

        [HttpGet]
        [Authorize(Roles = "Dueno")]
        public IActionResult BuscarCita(int id)
        {
            var idStr = HttpContext.Session.GetString("IdDueno");
            if (!int.TryParse(idStr, out int idDueno))
                return RedirectToAction("Login", "Login");

            var cita = _cita.ObtenerCita(id, idDueno);

            if (cita == null)
            {
                TempData["Mensaje"] = "La cita no existe o no le pertenece.";
                return RedirectToAction("MisCitasDueno");
            }

            var mascotas = _mascota.ListadoMascotaPorDueno(idDueno);
            ViewBag.Mascotas = mascotas;
            return View(cita);
        }

        [HttpPost]
        [Authorize(Roles = "Dueno")]
        public IActionResult ActualizarCita(EditarCitaViewModel model)
        {
            var idStr = HttpContext.Session.GetString("IdDueno");
            if (!int.TryParse(idStr, out int idDueno))
                return RedirectToAction("Login", "Login");

            TempData["Mensaje"] = _cita.Actualizar(model, idDueno);
            return RedirectToAction("MisCitasDueno");
        }

        //------------------------------------------------
        private void CargarEstados(int? estadoSeleccionado = null)
        {
            ViewBag.ListaEstados = _estadoCitaService.ObtenerEstadosParaFiltro(estadoSeleccionado);
        }

        [HttpGet]
        [Authorize(Roles = "Veterinario")]
        public IActionResult MisCitas(int? IdEstadoFiltro, string nombreDueno)
        {
            return ObtenerCitasYMostrarVista(IdEstadoFiltro, nombreDueno);
        }

        private IActionResult ObtenerCitasYMostrarVista(int? IdEstadoFiltro, string nombreDueno)
        {
            CargarEstados(IdEstadoFiltro);

            ViewBag.BusquedaNombre = nombreDueno;

            string idVetSession = HttpContext.Session.GetString("IdVeterinario");

            if (string.IsNullOrEmpty(idVetSession))
            {
                return RedirectToAction("Login", "Login");
            }

            int idVeterinarioReal = int.Parse(idVetSession);

            try
            {
                IEnumerable<DetalleCitaViewModel> listaCitas =
                    _cita.ListarCitasPorVeterinario(idVeterinarioReal, IdEstadoFiltro, nombreDueno);

                ViewBag.Filtro = IdEstadoFiltro.HasValue ? $"Estado ID: {IdEstadoFiltro.Value}" : "TODOS los Estados";
                ViewBag.Veterinario = idVeterinarioReal;

                return View("MisCitasVeterinario", listaCitas);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al listar las citas del veterinario {IdVeterinario}", idVeterinarioReal);
                ViewBag.Error = "No se pudieron cargar las citas en este momento.";
                return View("MisCitasVeterinario", new List<DetalleCitaViewModel>());
            }
        }

        [HttpGet]
        [Authorize(Roles = "Veterinario")]
        public IActionResult VerDetalle(int idCita)
        {
            if (idCita <= 0)
            {
                return RedirectToAction("MisCitas");
            }

            if (!int.TryParse(HttpContext.Session.GetString("IdVeterinario"), out var veterinario)
                || _cita.ObtenerMascotaDeCitaAsignada(idCita, veterinario) is null)
                return Forbid();

            DetalleCita detalle = _cita.VerDetalleCita(idCita);

            if (detalle == null)
            {
                TempData["MensajeError"] = $"No se encontró el detalle para la Cita ID: {idCita}";
                return RedirectToAction("MisCitas");
            }
            return View(detalle);
        }

        [HttpGet]
        [Authorize(Roles = "Veterinario")]
        public IActionResult EstadoCita(int id)
        {
            if (!int.TryParse(HttpContext.Session.GetString("IdVeterinario"), out var veterinario)
                || _cita.ObtenerMascotaDeCitaAsignada(id, veterinario) is null)
                return Forbid();

            var cita = _cita.ObtenerCitaPorId(id);

            if (cita == null)
            {
                TempData["MensajeError"] = "No se encontró la cita solicitada.";
                return RedirectToAction("MisCitas");
            }

            return View(cita);
        }

        [HttpPost]
        [Authorize(Roles = "Veterinario")]
        public IActionResult CambiarEstado(int idCita, int nuevoIdEstado)
        {
            if (!int.TryParse(HttpContext.Session.GetString("IdVeterinario"), out int idVeterinario))
                return RedirectToAction("Login", "Login");
            int res = _cita.ActualizarEstadoCita(idCita, nuevoIdEstado, idVeterinario);

            if (res > 0)
                TempData["MensajeExito"] = "Estado actualizado correctamente.";
            else
                TempData["MensajeError"] = "No se pudo cambiar el estado.";

            return RedirectToAction("MisCitas");
        }

    }
}
