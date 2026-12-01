namespace VetCarePro.Services;

public sealed class OllamaOptions
{
    public const string Seccion = "InteligenciaArtificial:Ollama";
    public bool Habilitado { get; init; } = true;
    public bool PermitirServicioDocker { get; init; }
    public string BaseUrl { get; init; } = "http://127.0.0.1:11434";
    public string Modelo { get; init; } = "qwen3:4b-instruct-2507-q4_K_M";
    public int TimeoutSegundos { get; init; } = 60;
    public double Temperatura { get; init; }
    public int Contexto { get; init; } = 16384;
    public int MaxTokens { get; init; } = 96;
    public double TemperaturaConversacion { get; init; } = 0.4;
    public int MaxTokensConversacion { get; init; } = 350;

    public bool EsValida(bool enContenedor = false) =>
        Uri.TryCreate(BaseUrl, UriKind.Absolute, out var uri)
        && uri.Scheme == Uri.UriSchemeHttp
        && (uri.Host is "127.0.0.1" or "[::1]"
            || enContenedor && PermitirServicioDocker && uri.Host == "ollama" && uri.Port == 11434)
        && uri.UserInfo.Length == 0
        && uri.PathAndQuery == "/"
        && uri.Fragment.Length == 0
        && !string.IsNullOrWhiteSpace(Modelo) && Modelo.Length <= 128
        && TimeoutSegundos is >= 1 and <= 180
        && Temperatura is >= 0 and <= 1
        && Contexto is >= 1024 and <= 32768
        && MaxTokens is >= 32 and <= 256
        && TemperaturaConversacion is >= 0 and <= 1
        && MaxTokensConversacion is >= 64 and <= 512;
}
