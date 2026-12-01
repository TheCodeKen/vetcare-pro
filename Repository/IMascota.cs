using VetCarePro.Models;

namespace VetCarePro.Repository
{
    public interface IMascota : ICrud<Mascota>, IConsulta<Mascota>
    {
        IEnumerable<Mascota> BuscarMascotasPorDueno(int idDueno);
    }
}