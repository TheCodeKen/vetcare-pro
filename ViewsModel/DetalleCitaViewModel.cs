using System;

namespace VetCarePro.ViewsModel
{
    public class DetalleCitaViewModel
    {
        public int idcita { get; set; }
        public DateTime fechacita { get; set; }
        public TimeSpan horacita { get; set; }
        public string estado { get; set; }
        public string especie { get; set; }
        public string nombremascota { get; set; }
        public string nombredueno { get; set; }
    }
}