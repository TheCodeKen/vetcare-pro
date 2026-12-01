using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using VetCarePro.Controllers;
using VetCarePro.Models;
using VetCarePro.Repository;
using VetCarePro.Services;

namespace VetCarePro.Tests;

public class DemoSqlTests
{
    private const string Demo = "Server=sql,1433;Database=Veterinario_Demo;User ID=veterinaria_app;Password=SoloParaPruebas!1;Encrypt=True";

    [Fact]
    public void ConservaPerfilVisualStudio()
    {
        using var doc = JsonDocument.Parse(Leer("Properties/launchSettings.json"));
        var perfil = doc.RootElement.GetProperty("profiles").GetProperty("https");
        Assert.Equal("Development", perfil.GetProperty("environmentVariables").GetProperty("ASPNETCORE_ENVIRONMENT").GetString());
        Assert.Equal(true, perfil.GetProperty("applicationUrl").GetString()!.StartsWith("https://localhost:"));
        Assert.False(ConfiguracionDemoDocker.ValidarEntorno("Development", false,
            @"Server=maquina\instancia;Database=Veterinario;Trusted_Connection=True"));
    }

    [Fact]
    public void ValidaConexionSqlDelContenedor() =>
        Assert.Equal(true, ConfiguracionDemoDocker.ValidarEntorno("DemoDocker", true, Demo));

    [InlineData("Development", true, Demo)]
    [InlineData("DemoDocker", false, Demo)]
    [InlineData("DemoDocker", true, "Server=host.docker.internal;Database=Veterinario_Demo;Trusted_Connection=True")]
    [InlineData("DemoDocker", true, Demo + ";Database=Veterinario")]
    [InlineData("DemoDocker", true, Demo + ";Integrated Security=True")]
    [InlineData("DemoDocker", true, Demo + ";User ID=sa")]
    [InlineData("DemoDocker", true, Demo + ";Encrypt=False")]
    [InlineData("DemoDocker", true, Demo + ";Failover Partner=host.docker.internal")]
    [InlineData("DemoDocker", true, "cadena malformada")]
    public async Task RechazaConfiguracionFueraDelEntorno(string entorno, bool contenedor, string cadena) =>
        await Assert.ThrowsAnyAsync<InvalidOperationException>(() =>
        {
            ConfiguracionDemoDocker.ValidarEntorno(entorno, contenedor, cadena);
            return Task.CompletedTask;
        });

    [InlineData("dueno01@example.com")]
    [InlineData("veterinario01@example.com")]
    public void CompruebaHashDeCuentaDemo(string correo)
    {
        var hash = Regex.Match(Leer("database/03_seed_data.sql"),
            Regex.Escape(correo) + @"'\s*,\s*N?'(\$2[aby]\$\d{2}\$[./A-Za-z0-9]{53})'").Groups[1].Value;
        Assert.Equal(60, hash.Length);
        Assert.Equal(true, BCrypt.Net.BCrypt.Verify("DemoVet2026!", hash));
    }

    [Fact]
    public void PermisosExecuteCoincidenConProcedimientosDelDao()
    {
        var permisos = Regex.Matches(Leer("database/04_demo_permissions.sql"),
            @"GRANT EXECUTE ON OBJECT::dbo\.\[(sp_\w+)\]").Select(m => m.Groups[1].Value)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var accesos = Directory.EnumerateFiles(Path.Combine(Raiz(), "DAO"), "*.cs")
            .SelectMany(f => Regex.Matches(File.ReadAllText(f), @"""(sp_\w+)""")).Select(m => m.Groups[1].Value);
        Assert.Equal(true, permisos.SetEquals(accesos));
    }

    [Fact]
    public void InicializadorDeclaraElOrdenDelDemo()
    {
        var archivos = new[] { "01_schema.sql", "02_stored_procedures.sql", "03_seed_data.sql", "04_demo_permissions.sql" };
        Assert.Equal(true, Leer("docker/sql-init.sh").Contains($"scripts=({string.Join(' ', archivos)})"));
        foreach (var archivo in archivos)
            Assert.False(string.IsNullOrWhiteSpace(Leer("database/" + archivo)));
    }

    [Fact]
    public void VeterinarioSoloPuedeRegistrarLaCitaAsignada()
    {
        var cita = DispatchProxy.Create<ICita, RepositorioSimulado>();
        var stub = (RepositorioSimulado)(object)cita;
        var historial = DispatchProxy.Create<IHistorial, RepositorioSimulado>();
        var captura = (RepositorioSimulado)(object)historial;
        var controlador = new HistorialController(new HistorialService(historial), new CitaService(null!, cita))
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = OllamaServiceTests.CrearControladorConSesion(null!, "42").HttpContext
            }
        };
        controlador.HttpContext.Session.SetString("IdVeterinario", "7");
        stub.Responder = (nombre, args) => nombre == nameof(ICita.ObtenerMascotaDeCitaAsignada)
            && (int)args[0]! == 20 && (int)args[1]! == 7 ? 31 : null;
        HistorialMedico? registrado = null;
        captura.Responder = (nombre, args) =>
        {
            Assert.Equal(nameof(IHistorial.RegistrarAtencionMedica), nombre);
            registrado = (HistorialMedico)args[0]!;
            return 0;
        };
        Assert.Equal(true, controlador.CrearHistorial(99) is ForbidResult);
        Assert.Equal(true, controlador.CrearHistorial(new HistorialMedico { IdCita = 99 }) is ForbidResult);
        Assert.Null(registrado);
        controlador.CrearHistorial(new HistorialMedico { IdCita = 20, IdMascota = 99, IdVeterinario = 99 });
        Assert.Equal(31, registrado!.IdMascota);
        Assert.Equal(7, registrado.IdVeterinario);
    }

    [Fact]
    public void CerrarSesionExigePostYAntifalsificacion()
    {
        var accion = typeof(LoginController).GetMethod(nameof(LoginController.Salir))!;
        Assert.Equal(true, accion.IsDefined(typeof(HttpPostAttribute)));
        Assert.Equal(true, accion.IsDefined(typeof(ValidateAntiForgeryTokenAttribute)));
    }

    [Fact]
    public void VeterinarioNoPuedeVerDetalleNiEstadoDeCitaAjena()
    {
        var cita = DispatchProxy.Create<ICita, RepositorioSimulado>();
        var stub = (RepositorioSimulado)(object)cita;
        var controlador = new CitaController(new CitaService(null!, cita), null!, null!,
            NullLogger<CitaController>.Instance)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = OllamaServiceTests.CrearControladorConSesion(null!, "42").HttpContext
            }
        };
        controlador.HttpContext.Session.SetString("IdVeterinario", "7");
        stub.Responder = (nombre, args) =>
        {
            Assert.Equal(nameof(ICita.ObtenerMascotaDeCitaAsignada), nombre);
            Assert.Equal(7, (int)args[1]!);
            return null;
        };
        Assert.Equal(true, controlador.VerDetalle(20) is ForbidResult);
        Assert.Equal(true, controlador.EstadoCita(20) is ForbidResult);
    }

    [Fact]
    public void DuenoNoConsultaHistorialCuandoLaCitaNoLePertenece()
    {
        var cita = DispatchProxy.Create<ICita, RepositorioSimulado>();
        var stub = (RepositorioSimulado)(object)cita;
        var historial = DispatchProxy.Create<IHistorial, RepositorioSimulado>();
        var controlador = new HistorialController(new HistorialService(historial), new CitaService(null!, cita))
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = OllamaServiceTests.CrearControladorConSesion(null!, "42").HttpContext
            }
        };
        stub.Responder = (nombre, args) =>
        {
            Assert.Equal(nameof(ICita.BuscarCita), nombre);
            Assert.Equal(42, (int)args[1]!);
            return null;
        };
        Assert.Equal(true, controlador.VerMiHistorial(20) is ForbidResult);
    }

    private static string Leer(string ruta) => File.ReadAllText(Path.Combine(Raiz(), ruta));

    private static string Raiz()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "VetCarePro.sln")))
                return dir.FullName;
        throw new InvalidOperationException("No se localizó la raíz de la solución.");
    }

    public class RepositorioSimulado : DispatchProxy
    {
        public Func<string, object?[], object?> Responder { get; set; } =
            (nombre, _) => throw new InvalidOperationException("Llamada inesperada: " + nombre);

        protected override object? Invoke(MethodInfo? metodo, object?[]? argumentos) =>
            Responder(metodo!.Name, argumentos ?? []);
    }
}
