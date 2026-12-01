namespace VetCarePro.Repository
{
    /// <summary>
    /// Consultas que usa el asistente virtual (chatbot) del dueño.
    /// </summary>
    public interface IChat
    {
        string ObtenerMascotas(int idDueno);
        string ObtenerCitas(int idDueno);
        string BuscarCitaPorTexto(int idDueno, string terminoBusqueda);
        string ObtenerHistorialMedico(int idDueno, string mascota);
        string ConsultarPrecios(string servicio);
        string ConsultarUltimoPago(int idDueno);
        string ConsultarDisponibilidad(string diaTexto);
        List<DateTime> ObtenerDiasConCupo(IEnumerable<DateTime> fechas);
    }
}
