using System.Globalization;

namespace VetCarePro.Services;

public static class MemoriaEducativa
{
    private const string Clave = "Chat:TemaEducativo";
    private static readonly string[] Temas =
        ["cachorros", "gatos", "perros", "higiene", "prevención", "alimentación", "comportamiento"];

    public static bool EsTemaPermitido(string? tema) => Temas.Contains(tema, StringComparer.Ordinal);

    public static string? Leer(ISession sesion, int idDueno, DateTimeOffset ahora)
    {
        var campos = sesion.GetString(Clave)?.Split('|');
        if (campos is { Length: 3 }
            && int.TryParse(campos[0], CultureInfo.InvariantCulture, out var propietario) && propietario == idDueno
            && long.TryParse(campos[1], CultureInfo.InvariantCulture, out var expiracion)
            && ahora.ToUnixTimeSeconds() < expiracion && EsTemaPermitido(campos[2]))
            return campos[2];

        if (campos is not null)
            sesion.Remove(Clave);
        return null;
    }

    public static void Guardar(ISession sesion, int idDueno, string? tema, DateTimeOffset ahora, int minutos)
    {
        if (minutos <= 0 || !EsTemaPermitido(tema))
        {
            sesion.Remove(Clave);
            return;
        }

        var expiracion = ahora.AddMinutes(Math.Min(minutos, 60)).ToUnixTimeSeconds();
        sesion.SetString(Clave, FormattableString.Invariant($"{idDueno}|{expiracion}|{tema}"));
    }
}
