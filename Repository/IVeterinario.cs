using VetCarePro.Models;
using VetCarePro.ViewsModel;

namespace VetCarePro.Repository
{
    public interface IVeterinario:ICrud<Veterinario>, IConsulta<Veterinario>
    {
        Veterinario ObtenerVeterinarioPorId(int idVeterinario);
        ResumenVeterinarioViewModel ObtenerResumen(int idVeterinario);
    }
}
