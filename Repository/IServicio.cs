using VetCarePro.Models;

namespace VetCarePro.Repository
{
    public interface IServicio
    {
        IEnumerable<Servicio> Listar();
    }
}
