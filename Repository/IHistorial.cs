using VetCarePro.Models;

namespace VetCarePro.Repository
{
    public interface IHistorial
    {
        IEnumerable<HistorialMedico> ListarHistorialesPorVeterinario(int idVeterinario);
        HistorialMedico ObtenerInfoInicial(int idCita);
        int RegistrarAtencionMedica(HistorialMedico model);
        IEnumerable<HistorialMedico> VerMiHistorialMedico(int idCita);
    }
}
