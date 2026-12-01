using Microsoft.Data.SqlClient;

namespace VetCarePro.Services;

public static class ConfiguracionDemoDocker
{
    public static bool ValidarEntorno(string entorno, bool enContenedor, string? cadena)
    {
        var demo = string.Equals(entorno, "DemoDocker", StringComparison.OrdinalIgnoreCase);
        if (!demo && !enContenedor)
            return false;

        if (demo && enContenedor && EsConexionDemo(cadena))
            return true;

        throw new InvalidOperationException("El contenedor requiere DemoDocker y la conexión SQL exclusiva de Compose.");
    }

    private static bool EsConexionDemo(string? cadena)
    {
        try
        {
            var sql = new SqlConnectionStringBuilder(cadena);
            return sql.DataSource == "sql,1433" && sql.InitialCatalog == "Veterinario_Demo"
                && sql.UserID == "veterinaria_app" && !sql.IntegratedSecurity
                && sql.Authentication is SqlAuthenticationMethod.NotSpecified or SqlAuthenticationMethod.SqlPassword
                && !string.IsNullOrWhiteSpace(sql.Password) && string.IsNullOrEmpty(sql.FailoverPartner)
                && string.IsNullOrEmpty(sql.AttachDBFilename) && sql.Encrypt != SqlConnectionEncryptOption.Optional;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }
}
