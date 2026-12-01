using System.ComponentModel.DataAnnotations;

namespace VetCarePro.ViewsModel
{
    public class EditarCitaViewModel
    {
        public int IdCita { get; set; }
        public int IdMascota { get; set; }
        public string? Motivo { get; set; }
    }
}
