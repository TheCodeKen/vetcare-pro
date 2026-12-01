using VetCarePro.Models;
using VetCarePro.Repository;

namespace VetCarePro.Services
{
    public class ServicioService
    {
        private readonly IServicio _servicio;

        public ServicioService(IServicio servicio)
        {
            _servicio = servicio;
        }

        public IEnumerable<Servicio> Listar()
        {
            return _servicio.Listar();
        }
    }
}
