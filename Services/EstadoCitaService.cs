using Microsoft.AspNetCore.Mvc.Rendering;
using VetCarePro.Models;
using VetCarePro.Repository;

namespace VetCarePro.Services
{
    public class EstadoCitaService
    {
        IEstadoCita _estadoCita;

        public EstadoCitaService(IEstadoCita estadoCita)
        {
            _estadoCita = estadoCita;
        }

        public IEnumerable<SelectListItem> ObtenerEstadosParaFiltro(int? estadoSeleccionadoId)
        {
            IEnumerable<EstadoCita> estadosDb = _estadoCita.ListarEstados();

            var listaFiltro = estadosDb.Select(e => new SelectListItem
            {
                Value = e.IdEstado.ToString(),
                Text = e.Estado,
                Selected = estadoSeleccionadoId.HasValue && e.IdEstado == estadoSeleccionadoId.Value
            }).ToList();

            listaFiltro.Insert(0, new SelectListItem
            {
                Value = null,
                Text = "-- Todos los Estados --",
                Selected = !estadoSeleccionadoId.HasValue
            });

            return listaFiltro;
        }
    }
}
