using VetCarePro.Constants;
using VetCarePro.DAO;
using VetCarePro.Models;
using VetCarePro.Repository;
using VetCarePro.ViewsModel;

namespace VetCarePro.Services
{
    public class CitaService
    {
        IAgenda _agenda;
        ICita _cita;

        public CitaService(IAgenda agenda, ICita cita)
        {
            _agenda = agenda;
            _cita = cita;
        }

        public IEnumerable<AgendaDisponibilidadViewModel> ConsultarDisponibilidad(DateOnly fecha)
        {
            return _agenda.BuscarDisponibilidad(fecha);
        }

        public AgendaVeterinario ObtenerAgendaPorId(int idAgenda)
        {
            return _agenda.buscar(idAgenda);
        }

        public TimeSpan? ObtenerHoraSugerida(int idAgenda, DateOnly fecha, string horaDeseada, int duracion)
        {
            if (duracion <= 0 || !TimeSpan.TryParse(horaDeseada, out var hora)) return null;
            var agenda = _agenda.buscar(idAgenda);
            if (agenda == null) return null;
            int min = (int)hora.TotalMinutes;
            var candidata = TimeSpan.FromMinutes(min - (min % duracion));
            if (candidata < agenda.HoraInicio) candidata = agenda.HoraInicio;
            var ocupadas = _agenda.ObtenerHorasOcupadas(idAgenda, fecha).ToHashSet();
            bool esHoy = fecha == DateOnly.FromDateTime(DateTime.Today);
            while (candidata < agenda.HoraFin)
            {
                bool pasada = esHoy && candidata <= DateTime.Now.TimeOfDay;
                if (!pasada && !ocupadas.Contains(candidata)) return candidata;
                candidata = candidata.Add(TimeSpan.FromMinutes(duracion));
            }
            return null;
        }


        public int RegistrarCita(RegistrarCitaViewModel vm, int idDueno)
        {

            Cita cita = new Cita()
            {
                IdAgenda = vm.IdAgenda,
                IdDueno = idDueno,
                IdMascota = vm.IdMascota,
                FechaCita = DateOnly.FromDateTime(vm.FechaCita),
                HoraCita = vm.HoraCita,
                Motivo = vm.Motivo
            };

            return _cita.RegistrarCita(cita); 
        }

        public IEnumerable<CitaListadoViewModel> MisCitas(int idDueno)
        {
            return _cita.MisCitas(idDueno);
        }

        public CitaListadoViewModel ObtenerCita(int idCita, int idDueno)
        {
            return _cita.BuscarCita(idCita, idDueno);
        }

        public string Actualizar(EditarCitaViewModel model, int idDueno)
        {
            if (model.IdCita <= 0)
                return "Cita inválida";

            if (model.IdMascota <= 0)
                return "Debe seleccionar una mascota";

            if (string.IsNullOrWhiteSpace(model.Motivo))
                return "El motivo no puede estar vacío";

            var cita = new Cita
            {
                IdCita = model.IdCita,
                IdMascota = model.IdMascota,
                Motivo = model.Motivo,
                IdDueno = idDueno
            };

            return _cita.actualizar(cita);
        }

        //----------------------------------------------
        public IEnumerable<DetalleCitaViewModel> ListarCitasPorVeterinario(int idVeterinario, int? idEstado, string nombreDueno)
        {
            return _cita.ListarCitasPorVeterinario(idVeterinario, idEstado, nombreDueno);
        }

        public DetalleCita VerDetalleCita(int idCita)
        {
            return _cita.VerDetalleCita(idCita);
        }

        public int? ObtenerMascotaDeCitaAsignada(int idCita, int idVeterinario) =>
            _cita.ObtenerMascotaDeCitaAsignada(idCita, idVeterinario);

        public int ActualizarEstadoCita(int idCita, int nuevoIdEstado, int? idVeterinario = null)
        {
            return _cita.ActualizarEstadoCita(idCita, nuevoIdEstado, idVeterinario);
        }
        public DetalleCitaViewModel ObtenerCitaPorId(int idCita)
        {
            return _cita.ObtenerCitaPorId(idCita);
        }

        //-----REPORTE CITA SEMANAL
        public Paginado<ReporteCitaSemanalVM> ObtenerReporteSemana(int idVeterinario,DateOnly fecha, int page, int pageSize)
        {
            return _cita.ReporteCitaSemana(
                idVeterinario,
                fecha,
                page,
                pageSize
            );
        }

        public Paginado<ReporteCitaSemanalVM> ObtenerReporteMensual(int idVeterinario, DateOnly fechaInicio, DateOnly fechaFin, int page, int pageSize)
        {
            return _cita.ReporteCitaMes(
                idVeterinario,
                fechaInicio,
                fechaFin,
                page,
                pageSize
            );
        }

    }
}
