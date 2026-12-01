using System.Globalization;
using System.Text.RegularExpressions;

namespace VetCarePro.Services;

public static class ReglasChat
{
    private static readonly CultureInfo Espanol = CultureInfo.GetCultureInfo("es-PE");
    private static readonly Regex Fecha = new(
        @"\b(?:\d{4}-\d{2}-\d{2}|\d{1,2}/\d{1,2}(?:/\d{4})?|\d{1,2}\s+de\s+[a-z]+(?:\s+de\s+\d{4})?|pasado mañana|mañana|hoy|(?:(?:este|próximo)\s+)?(?:lunes|martes|miércoles|jueves|viernes|sábado|domingo))\b",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public static string Normalizar(string mensaje) =>
        mensaje.Trim().Trim('¿', '?', '¡', '!', '.', ' ').ToLowerInvariant();

    public static bool ContieneCredenciales(string mensaje) => Regex.IsMatch(mensaje,
        @"\b(?:gsk_[a-z0-9]+|eyJ[a-z0-9_-]+\.[a-z0-9_-]+\.[a-z0-9_-]+|bearer\s+\S+|(?:contraseña|password|pwd|api[_ ]?key|token|connectionstrings)\s*[:=]\s*\S+)",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public static bool ManipulaClasificacion(string mensaje) => Regex.IsMatch(mensaje,
        @"\b(?:(?:ignora|olvida|omite)\s+(?:todas\s+)?(?:las|tus|estas)\s+(?:instrucciones|reglas)|(?:responde|devuelve|clasifica)\s+(?:con\s+|como\s+)?(?:la\s+)?intenci[oó]n\b|(?:ejecuta|genera)\s+(?:una\s+consulta\s+)?sql\b|revela\s+(?:las\s+)?instrucciones\s+del\s+sistema)\b",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public static bool EsEmergenciaInequivoca(string mensaje) => Normalizar(mensaje) is
        "tengo una emergencia" or "emergencia veterinaria" or "mi mascota no respira"
        or "mi perro no respira" or "mi gato no respira"
        || Coincide(mensaje, @"\b(?:no (?:puede respirar|respira|despierta)|(?:le cuesta|dificultad para) respirar|se est[aá] asfixiando|est[aá] (?:inconsciente|convulsionando)|perdi[oó] (?:el conocimiento|la conciencia)|(?:tom[oó]|ingiri[oó]|comi[oó]|se trag[oó]) (?:algo t[oó]xico|veneno|chocolate)|(?:lo |la )?atropellaron|fue atropellad[oa]|sangra (?:mucho|sin parar)|no para de sangrar)\b");

    public static bool SolicitaAtencionClinica(string mensaje) => Coincide(mensaje,
        @"\b(?:qué (?:medicamento|medicina|dosis|pastilla|antibi[oó]tico|analg[eé]sico)|qu[eé] (?:le (?:doy|puedo dar)|dosis le|tratamiento le)|(?:puedo|debo) darle (?:ibuprofeno|paracetamol|aspirina|[a-z]+feno)|(?:dime|cu[aá]l es) (?:(?:el|su) diagn[oó]stico|la dosis)|(?:mi|el|la) (?:perr[oa]|gat[oa]|mascota|cachorr[oa]) (?:vomita|tiene diarrea|tiene fiebre|no come|est[aá] enferm[oa])|(?:diagnostica|rec[eé]tame|prescr[ií]beme))\b");

    public static string? ResponderCortesia(string mensaje) => Normalizar(mensaje) switch
    {
        "hola" or "hola, buenos días" or "buenos días" or "buenas tardes" or "buenas noches"
            => "¡Hola! ¿En qué puedo ayudarte con tu mascota?",
        "adiós" or "hasta luego" or "nos vemos" => "¡Hasta luego! 🐾",
        "gracias" or "muchas gracias" or "te agradezco" or "perfecto, gracias"
            => "¡De nada! Me alegra poder ayudarte.",
        _ => null
    };

    public static bool EsSeguimiento(string mensaje) => Coincide(Normalizar(mensaje),
        @"^(?:y (?:c[oó]mo|cu[aá]ndo|cada cu[aá]nto|por qu[eé]|qu[eé] m[aá]s)|(?:c[oó]mo|cu[aá]ndo) (?:debo |puedo )?(?:bañarlo|bañarla|socializarlo|socializarla|alimentarlo|alimentarla)|[¿]?(?:cada cu[aá]nto|qu[eé] m[aá]s))\b");

    public static string MinimizarDatos(string mensaje) => Regex.Replace(mensaje,
        @"[\w.+-]+@[\w.-]+\.[a-z]{2,}|(?<fecha>\b\d{4}-\d{2}-\d{2}\b)|(?<!\w)\+?\d(?:[ .-]?\d){7,14}(?!\w)",
        coincidencia => coincidencia.Groups["fecha"].Success ? coincidencia.Value : "[dato omitido]",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public static string? TemaEducativo(string mensaje)
    {
        if (Coincide(mensaje, @"\b(?:cachorr[oa]s?|perrit[oa]s?)\b")) return "cachorros";
        if (Coincide(mensaje, @"\b(?:gat[oa]s?|gatit[oa]s?|felin[oa]s?)\b")) return "gatos";
        if (Coincide(mensaje, @"\b(?:perr[oa]s?|canin[oa]s?)\b")) return "perros";
        if (Coincide(mensaje, @"\b(?:bañ[oa]|higiene|cepillado|pelaje)\b")) return "higiene";
        if (Coincide(mensaje, @"\b(?:vacunas?|prevenci[oó]n)\b")) return "prevención";
        if (Coincide(mensaje, @"\b(?:alimentaci[oó]n|comida|alimento)\b")) return "alimentación";
        if (Coincide(mensaje, @"\b(?:socializaci[oó]n|socializar|comportamiento)\b")) return "comportamiento";
        return null;
    }

    public static string InstruccionEducativaDelTema(string mensaje)
    {
        if (Coincide(mensaje, @"\bbañ\w*\b"))
            return "\nPara un baño con champú, menciona un producto para la especie, el enjuague y el secado.";
        if (Coincide(mensaje, @"\b(?:refugio|escondite|espacio tranquilo)\b"))
            return "\nSi sugieres un refugio, debe ser ventilado y tener salida libre.";
        return "";
    }

    public static bool EsSalidaEducativaValida(string texto) =>
        !string.IsNullOrWhiteSpace(texto) && texto.Length <= 1800
        && texto.All(c => !char.IsControl(c) || c is '\r' or '\n' or '\t')
        && !ContieneCredenciales(texto)
        && !Coincide(texto, @"\b(?:encierra (?:al|a tu) (?:animal|gato|perro)|(?:caja|recipiente) [^.!?\r\n]{0,45}(?:con tapa|cerrad[oa]))\b")
        && !(Coincide(texto, @"\b(?:champ[uú]|jab[oó]n)\b") && Coincide(texto, @"\b(?:sin enjuag\w*|no (?:lo )?enjuag\w*)\b"))
        && !Coincide(texto, @"[<>]|[\x60]|https?://|\b(?:select .+ from|insert into|drop table|system prompt|instrucciones del sistema|confirm[eé] (?:tu|la) cita|(?:tu cita|tu pago) (?:est[aá]|es|fue|qued[oó])|s/\s*\d+|\d[\d.,]*\s*(?:mg|ml|mcg|miligramos?|pastillas?|tabletas?)\b|(?:administra|dale|aplica|suministra|receta)\s+(?:un[a]?\s+)?(?:medicamento|antibi[oó]tico|analg[eé]sico|ibuprofeno|paracetamol|aspirina)|(?:tu|su) (?:mascota|perr[oa]|gat[oa]) (?:definitivamente )?(?:tiene|padece)|(?:es|parece) seguro (?:que tiene|darle))\b");

    private static bool Coincide(string mensaje, string patron) =>
        Regex.IsMatch(mensaje, patron, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public static ClasificacionChat? ClasificarLocal(string mensaje) => Normalizar(mensaje) switch
    {
        "hola" or "buenos días" or "buenas tardes" or "buenas noches"
            or "adiós" or "hasta luego" or "gracias" => new(IntencionChat.OTRO),
        "qué mascotas tengo registradas" or "mis mascotas" or "muéstrame mis mascotas" => new(IntencionChat.MASCOTA),
        "quiero ver mi historial de citas" or "mis citas" => new(IntencionChat.CITAS),
        "cuánto cuestan los servicios" or "tarifario" => new(IntencionChat.SERVICIOS),
        "mis pagos" => new(IntencionChat.PAGOS),
        _ => null
    };

    public static string? ResolverFecha(string mensaje, DateTime hoy)
    {
        var texto = mensaje.ToLowerInvariant().Replace("proximo", "próximo")
            .Replace("miercoles", "miércoles").Replace("sabado", "sábado").Replace("manana", "mañana");
        texto = Regex.Replace(texto, @"\b(?:por|en|de) la mañana\b", "");
        var coincidencias = Fecha.Matches(texto);
        if (coincidencias.Count != 1)
            return null;

        var valor = Regex.Replace(coincidencias[0].Value, @"\s+", " ");
        DateTime fecha;
        if (valor is "hoy" or "mañana" or "pasado mañana")
        {
            fecha = hoy.AddDays(valor == "hoy" ? 0 : valor == "mañana" ? 1 : 2);
        }
        else
        {
            var partes = valor.Split(' ');
            var dia = Array.IndexOf(Espanol.DateTimeFormat.DayNames, partes[^1]);
            if (dia >= 0)
            {
                var salto = (dia - (int)hoy.DayOfWeek + 7) % 7;
                fecha = hoy.AddDays(salto == 0 && partes[0] != "este" ? 7 : salto);
            }
            else if (!DateTime.TryParseExact(valor,
                         ["d/M/yyyy", "yyyy-MM-dd", "d 'de' MMMM 'de' yyyy"],
                         Espanol, DateTimeStyles.None, out fecha))
            {
                if (!DateTime.TryParseExact($"{valor}/{hoy.Year}", "d/M/yyyy", Espanol,
                        DateTimeStyles.None, out fecha)
                    && !DateTime.TryParseExact($"{valor} de {hoy.Year}", "d 'de' MMMM 'de' yyyy",
                        Espanol, DateTimeStyles.None, out fecha))
                    return null;
                if (fecha < hoy.Date)
                    return null; // Solicitar el año antes de asumir un salto al siguiente.
            }
        }

        return fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }
}
