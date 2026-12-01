using VetCarePro.Models;
using VetCarePro.ViewsModel;

namespace VetCarePro.Repository
{
    public interface IDueno:ICrud<Dueno>, IConsulta<Dueno>
    {
        //agregar metodos especiales si se requieren
        Dueno BuscarDuenoPorId(int idDueno);
    }
}
