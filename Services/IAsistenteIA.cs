namespace VetCarePro.Services;

public enum IntencionChat
{
    MASCOTA, CITAS, BUSCAR, HISTORIAL, SERVICIOS, PAGOS, DISPONIBILIDAD, EMERGENCIA, OTRO,
    EDUCACION, FUERA_DE_DOMINIO, ATENCION_VETERINARIA
}

public sealed record ClasificacionChat(IntencionChat Intencion, string TerminoBusqueda = "");

public interface IAsistenteIA
{
    Task<ClasificacionChat?> ClasificarAsync(string mensaje, CancellationToken cancellationToken);
    Task<string?> GenerarRespuestaAsync(string mensaje, string? tema, CancellationToken cancellationToken);
}
