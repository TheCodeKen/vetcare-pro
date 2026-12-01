using VetCarePro.Models;

namespace VetCarePro.Repository
{
    public interface IEstadoCita
    {
        IEnumerable<EstadoCita> ListarEstados();
    }
}
