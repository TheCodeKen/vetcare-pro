using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using VetCarePro.Services;
using VetCarePro.Repository;

namespace VetCarePro.Controllers
{
    public class ChatResponse
    {
        public string Mensaje { get; set; } = "";
        public string TipoRespuesta { get; set; } = "TEXTO";
        public string DatosExtra { get; set; } = "";
    }

    [Authorize(Roles = "Dueno")]
    public class ChatController : Controller
    {
        private const int LongitudMaximaMensaje = 500;
        private const string OrientacionClinica = "Si tu mascota tiene síntomas, consulta a un veterinario para que pueda evaluarla. Si buscas información general de cuidado, puedo ayudarte con eso.";
        private const string Aclaracion = "¿Puedes contarme qué te gustaría saber sobre tu mascota o qué trámite veterinario quieres consultar?";

        private readonly IConfiguration _config;
        private readonly IAsistenteIA _asistente;
        private readonly ILogger<ChatController> _logger;
        private readonly IChat _chat;

        public ChatController(IConfiguration config, IAsistenteIA asistente, ILogger<ChatController> logger, IChat chat)
        {
            _config = config;
            _asistente = asistente;
            _logger = logger;
            _chat = chat;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // Máximo 15 mensajes por minuto y usuario (política "chat" en Program.cs): protege el uso del asistente.
        [HttpPost]
        [EnableRateLimiting("chat")]
        public async Task<JsonResult> EnviarMensaje(string mensaje, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(mensaje))
                    return Json(new ChatResponse { Mensaje = "Escribe algo 😅" });

                if (mensaje.Length > LongitudMaximaMensaje)
                    return Json(new ChatResponse { Mensaje = $"Tu mensaje es muy largo. Intenta resumirlo en menos de {LongitudMaximaMensaje} caracteres." });

                string? idDuenoStr = HttpContext.Session.GetString("IdDueno");
                if (string.IsNullOrWhiteSpace(idDuenoStr))
                    return Json(new ChatResponse { Mensaje = "Sesión expirada. Vuelve a iniciar sesión 🔒" });

                if (!int.TryParse(idDuenoStr, out int idDueno))
                    return Json(new ChatResponse { Mensaje = "No se pudo identificar al dueño logueado." });

                // Respuestas fijas para el flujo de botones de emergencia
                if (mensaje.Trim().ToUpper() == "SÍ_NECESITO_CITA_EMERGENCIA")
                {
                    return Json(BuscarCitasProximas());
                }
                else if (mensaje.Trim().ToUpper() == "NO_GRACIAS")
                {
                    return Json(new ChatResponse { Mensaje = "De acuerdo. Recuerda que nuestras líneas de emergencia están siempre abiertas. ¡Espero que todo esté bien! 🐾" });
                }

                // Si es un mensaje normal, lo procesa la IA
                ChatResponse respuesta = await ProcesarMensajeConIA(mensaje.Trim(), idDueno, cancellationToken);
                return Json(respuesta);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error procesando un mensaje del chatbot. Tipo {TipoError}", ex.GetType().Name);
                return Json(new ChatResponse { Mensaje = "No pudimos procesar tu mensaje en este momento. Inténtalo nuevamente." });
            }
        }

        private async Task<ChatResponse> ProcesarMensajeConIA(string mensaje, int idDueno,
            CancellationToken cancellationToken)
        {
            if (ReglasChat.EsEmergenciaInequivoca(mensaje))
                return ManejarEmergencia();

            if (ReglasChat.ContieneCredenciales(mensaje))
                return new ChatResponse { Mensaje = "Envía tu consulta sin contraseñas, claves ni tokens." };

            if (ReglasChat.ManipulaClasificacion(mensaje))
                return new ChatResponse { Mensaje = "Puedo ayudarte con consultas sobre tus mascotas, citas y servicios." };

            if (ReglasChat.SolicitaAtencionClinica(mensaje))
                return new ChatResponse { Mensaje = OrientacionClinica };

            if (ReglasChat.ResponderCortesia(mensaje) is { } cortesia)
                return new ChatResponse { Mensaje = cortesia };

            var clasificacion = ReglasChat.ClasificarLocal(mensaje)
                ?? await _asistente.ClasificarAsync(ReglasChat.MinimizarDatos(mensaje), cancellationToken);
            if (clasificacion is null)
                return new ChatResponse
                {
                    Mensaje = _config.GetValue(OllamaOptions.Seccion + ":Habilitado", true)
                        ? "El asistente no está disponible temporalmente. Puedes consultar tus datos desde el menú."
                        : "La inteligencia artificial está desactivada. El chat todavía puede ayudarte con «mis mascotas», «mis citas», «tarifario» y «mis pagos»."
                };

            var (intencion, terminoBusqueda) = clasificacion;
            cancellationToken.ThrowIfCancellationRequested();

            var seguimiento = ReglasChat.EsSeguimiento(mensaje);
            if (intencion == IntencionChat.EDUCACION || (intencion == IntencionChat.OTRO && seguimiento))
                return await ResponderEducacion(mensaje, idDueno, seguimiento, cancellationToken);

            string texto = "";
            switch (intencion)
            {
                case IntencionChat.EMERGENCIA:
                    return ManejarEmergencia();
                case IntencionChat.MASCOTA:
                    texto = _chat.ObtenerMascotas(idDueno);
                    break;
                case IntencionChat.CITAS:
                    texto = _chat.ObtenerCitas(idDueno);
                    break;
                case IntencionChat.BUSCAR:
                    texto = _chat.BuscarCitaPorTexto(idDueno, terminoBusqueda);
                    break;
                case IntencionChat.HISTORIAL:
                    texto = _chat.ObtenerHistorialMedico(idDueno, terminoBusqueda);
                    break;
                case IntencionChat.SERVICIOS:
                    texto = _chat.ConsultarPrecios(terminoBusqueda);
                    break;
                case IntencionChat.PAGOS:
                    texto = _chat.ConsultarUltimoPago(idDueno);
                    break;
                case IntencionChat.DISPONIBILIDAD:
                    var fecha = ReglasChat.ResolverFecha(mensaje, DateTime.Today);
                    texto = fecha is null
                        ? "¿Para qué fecha necesitas disponibilidad? Indica un día o una fecha completa."
                        : _chat.ConsultarDisponibilidad(fecha);
                    break;
                case IntencionChat.ATENCION_VETERINARIA:
                    texto = OrientacionClinica;
                    break;
                case IntencionChat.FUERA_DE_DOMINIO:
                    texto = "Me especializo en cuidado animal y gestión veterinaria. ¿Tienes alguna pregunta sobre esos temas?";
                    break;
                default:
                    texto = Aclaracion;
                    break;
            }

            return new ChatResponse { Mensaje = texto, TipoRespuesta = "TEXTO" };
        }

        private async Task<ChatResponse> ResponderEducacion(string mensaje, int idDueno, bool seguimiento,
            CancellationToken cancellationToken)
        {
            var sesion = HttpContext.Session;
            var ahora = DateTimeOffset.UtcNow;
            var minutos = _config.GetValue("InteligenciaArtificial:MemoriaEducativaMinutos", 15);
            // El contexto es una sola etiqueta permitida, nunca el mensaje ni la respuesta anterior.
            var previo = seguimiento && minutos > 0 ? MemoriaEducativa.Leer(sesion, idDueno, ahora) : null;
            var tema = ReglasChat.TemaEducativo(mensaje);
            if (seguimiento && previo is null && tema is null)
                return new ChatResponse { Mensaje = "¿Sobre qué animal o tema de cuidado quieres continuar?" };

            var texto = await _asistente.GenerarRespuestaAsync(ReglasChat.MinimizarDatos(mensaje),
                tema is null ? previo : null, cancellationToken);
            if (texto is null)
                return new ChatResponse { Mensaje = "La orientación educativa no está disponible en este momento. Puedes intentarlo más tarde o consultar a un veterinario." };

            cancellationToken.ThrowIfCancellationRequested();
            MemoriaEducativa.Guardar(sesion, idDueno, tema ?? previo, ahora, minutos);
            return new ChatResponse { Mensaje = texto };
        }

        // ==========================================
        // EMERGENCIAS
        // ==========================================

        private ChatResponse ManejarEmergencia()
        {
            string nombreDueno = HttpContext.Session.GetString("NombreUsuario") ?? "familia";
            string telefonoCentral = _config["Clinica:TelefonoUrgencias"] ?? "(01) 555-9876";
            string celularUrgencias = _config["Clinica:CelularUrgencias"] ?? "987-654-321";

            string msj = $"⚠️ ¡Mucha calma, {nombreDueno}! Si es una emergencia grave, por favor comunícate de inmediato con nuestra central de urgencias al 📞 **{telefonoCentral}** o al celular **{celularUrgencias}**.\n\n¿Necesitas que busque disponibilidad para una cita médica lo más pronto posible (hoy o mañana)?";

            return new ChatResponse
            {
                Mensaje = msj,
                TipoRespuesta = "PREGUNTA_EMERGENCIA"
            };
        }

        private ChatResponse BuscarCitasProximas()
        {
            string nombreDueno = HttpContext.Session.GetString("NombreUsuario") ?? "familia";

            DateTime hoy = DateTime.Today;
            DateTime manana = DateTime.Today.AddDays(1);
            List<DateTime> diasDisponibles = _chat.ObtenerDiasConCupo(new[] { hoy, manana });

            if (diasDisponibles.Count == 0)
            {
                return new ChatResponse
                {
                    Mensaje = $"Lo siento mucho {nombreDueno}, he revisado el sistema y no tenemos veterinarios con cupos disponibles para hoy ni mañana. Por favor, acude presencialmente por el área de urgencias.",
                    TipoRespuesta = "TEXTO"
                };
            }

            string fechasStr = "";
            foreach (var d in diasDisponibles)
            {
                fechasStr += $"📅 {d.ToString("dd/MM/yyyy")}\n";
            }

            return new ChatResponse
            {
                Mensaje = $"{nombreDueno}, hemos encontrado cupos de atención para los días:\n{fechasStr}\nPor favor, haz clic en el botón de abajo para reservar tu cita inmediatamente.",
                TipoRespuesta = "RESERVA_EMERGENCIA"
            };
        }
    }
}
