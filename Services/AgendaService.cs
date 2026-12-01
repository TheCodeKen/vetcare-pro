using VetCarePro.Models;
using VetCarePro.Repository;

namespace VetCarePro.Services
{
    public class AgendaService
    {
        IAgenda _agenda;
        public AgendaService(IAgenda agenda)
        {
            _agenda = agenda;
        }

        public IEnumerable<AgendaVeterinario> ListarAgendasVeterinario(int idVeterinario)
        {
            return _agenda.ListarAgendasVeterinario(idVeterinario);
        }
        public AgendaVeterinario ObtenerIdAgenda(int idAgenda)
        {
            return _agenda.buscar(idAgenda);
        }
        public int RegistrarAgenda(AgendaVeterinario model)
        {
            return _agenda.RegistrarAgenda(model);
        }

        public int ActualizarAgenda(AgendaVeterinario model)
        {
            return _agenda.ActualizarAgenda(model);
        }

        public int EliminarAgenda(int idAgenda)
        {
            return _agenda.EliminarAgenda(idAgenda);
        }

        public bool TieneCitasPendientes(int idAgenda)
        {
            return _agenda.TieneCitasPendientes(idAgenda);
        }
    }
}
