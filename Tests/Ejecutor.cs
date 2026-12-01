using System.Reflection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using VetCarePro.Services;

namespace VetCarePro.Tests;

[AttributeUsage(AttributeTargets.Method)]
internal sealed class FactAttribute : Attribute;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
internal sealed class InlineDataAttribute(params object?[] argumentos) : Attribute
{
    public object?[] Argumentos { get; } = argumentos;
}

internal static class Ejecutor
{
    public static async Task<int> Main(string[] argumentos)
    {
        if (argumentos is ["--ollama"])
            return await ProbarConexionLocal();
        if (argumentos is ["--conversacion"])
            return await ConversacionOllama.EjecutarAsync();

        var aprobadas = 0;
        var fallidas = 0;
        foreach (var pruebas in new object[] { new OllamaServiceTests(), new DemoSqlTests() })
        foreach (var metodo in pruebas.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        {
            var casos = metodo.GetCustomAttributes<InlineDataAttribute>().Select(caso => caso.Argumentos);
            if (metodo.IsDefined(typeof(FactAttribute)))
                casos = [Array.Empty<object?>()];

            foreach (var valores in casos)
            {
                try
                {
                    if (metodo.Invoke(pruebas, valores) is Task tarea)
                        await tarea;
                    aprobadas++;
                }
                catch (Exception ex)
                {
                    fallidas++;
                    Console.Error.WriteLine($"{metodo.Name}({string.Join(", ", valores)}): {ex.GetBaseException().Message}");
                }
            }
        }
        Console.WriteLine($"Pruebas unitarias: {aprobadas + fallidas}. Aprobadas: {aprobadas}. Fallidas: {fallidas}. Omitidas: 0.");
        return fallidas == 0 && aprobadas > 0 ? 0 : 1;
    }

    private static async Task<int> ProbarConexionLocal()
    {
        var opciones = new OllamaOptions();
        using var cliente = new HttpClient(new HttpClientHandler
        {
            AllowAutoRedirect = false, UseProxy = false, UseCookies = false
        }) { BaseAddress = new Uri(opciones.BaseUrl) };
        var servicio = new OllamaService(cliente, Options.Create(opciones), NullLogger<OllamaService>.Instance);
        var respuesta = await servicio.ClasificarAsync("Quiero revisar mis pagos anteriores.", default);
        Console.WriteLine($"Clasificación real mediante OllamaService: {respuesta?.Intencion.ToString() ?? "sin resultado"}.");
        return respuesta == new ClasificacionChat(IntencionChat.PAGOS) ? 0 : 1;
    }
}

internal static class Assert
{
    public static void Equal<T>(T esperado, T real)
    {
        if (!EqualityComparer<T>.Default.Equals(esperado, real))
            throw new InvalidOperationException($"Esperado: {esperado ?? (object)"null"}. Obtenido: {real ?? (object)"null"}.");
    }

    public static void Null(object? valor) => Equal(null, valor);
    public static void False(bool valor) => Equal(false, valor);

    public static async Task ThrowsAnyAsync<T>(Func<Task> accion) where T : Exception
    {
        try { await accion(); }
        catch (T) { return; }
        throw new InvalidOperationException($"Se esperaba una excepción {typeof(T).Name}.");
    }
}
