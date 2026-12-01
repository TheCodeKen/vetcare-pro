using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using VetCarePro.DAO;
using VetCarePro.Repository;
using VetCarePro.Services;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);
var enContenedor = string.Equals(Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER"),
    "true", StringComparison.OrdinalIgnoreCase);
var demoDocker = ConfiguracionDemoDocker.ValidarEntorno(builder.Environment.EnvironmentName,
    enContenedor, builder.Configuration.GetConnectionString("cn"));
if (demoDocker)
{
    builder.Services.AddDataProtection()
        .SetApplicationName("ProyectoVeterinaria.DemoDocker")
        .PersistKeysToFileSystem(new DirectoryInfo("/home/app/.aspnet/DataProtection-Keys"));
}

// MVC con validación automática del token antiforgery en todas las peticiones POST
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddOptions<OllamaOptions>()
    .BindConfiguration(OllamaOptions.Seccion)
    .Validate(opciones => opciones.EsValida(enContenedor),
        "Ollama requiere valores válidos y una URL HTTP en loopback o el servicio Docker autorizado.")
    .ValidateOnStart();
builder.Services.AddHttpClient<IAsistenteIA, OllamaService>((servicios, cliente) =>
    {
        var opciones = servicios.GetRequiredService<Microsoft.Extensions.Options.IOptions<OllamaOptions>>().Value;
        cliente.BaseAddress = new Uri(opciones.BaseUrl);
        cliente.Timeout = Timeout.InfiniteTimeSpan;
        cliente.MaxResponseContentBufferSize = 64 * 1024;
    })
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        AllowAutoRedirect = false,
        UseProxy = false,
        UseCookies = false
    });

// DAOs
builder.Services.AddScoped<IUsuario, UsuarioDAO>();
builder.Services.AddScoped<IDueno, DuenoDAO>();
builder.Services.AddScoped<IVeterinario, VeterinarioDAO>();
builder.Services.AddScoped<IMascota, MascotaDAO>();
builder.Services.AddScoped<IAgenda, AgendaDAO>();
builder.Services.AddScoped<ICita, CitaDAO>();
builder.Services.AddScoped<IEstadoCita, EstadoCitaDAO>();
builder.Services.AddScoped<IHistorial, HistorialDAO>();
builder.Services.AddScoped<IServicio, ServicioDAO>();
builder.Services.AddScoped<IChat, ChatDAO>();

// Services
builder.Services.AddScoped<DuenoService>();
builder.Services.AddScoped<MascotaService>();
builder.Services.AddScoped<VeterinarioService>();
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<CitaService>();
builder.Services.AddScoped<AgendaService>();
builder.Services.AddScoped<EstadoCitaService>();
builder.Services.AddScoped<HistorialService>();
builder.Services.AddScoped<ServicioService>();

// Autenticación por cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Login";          // si no estás logueado
        options.AccessDeniedPath = "/Login/Login";   // si tu rol no tiene permiso
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = demoDocker || builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
    });

// Sesión en memoria. Mismo tiempo que la cookie de autenticación para que no queden desfasadas.
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = demoDocker || builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
});

// Límite de uso del chatbot por usuario.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("chat", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.User.Identity?.Name
                          ?? httpContext.Connection.RemoteIpAddress?.ToString()
                          ?? "anonimo",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 15,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        context.HttpContext.Response.ContentType = "application/json; charset=utf-8";
        await context.HttpContext.Response.WriteAsync(
            "{\"mensaje\":\"Estás enviando mensajes muy rápido. Espera un momento e inténtalo de nuevo. ⏳\",\"tipoRespuesta\":\"TEXTO\",\"datosExtra\":\"\"}",
            cancellationToken);
    };
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // HSTS: 30 días por defecto, ver https://aka.ms/aspnetcore-hsts
    if (!demoDocker)
        app.UseHsts();
}

if (!demoDocker)
    app.UseHttpsRedirection();
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    await next();
});
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

// La autenticación va ANTES de la autorización
app.UseAuthentication();

// Si la sesión expiró pero la cookie sigue viva, se cierra la sesión de autenticación
// y se envía al login (así no queda un usuario "logueado" sin sus datos en sesión).
app.Use(async (context, next) =>
{
    if (context.User.Identity?.IsAuthenticated == true
        && string.IsNullOrEmpty(context.Session.GetString("IdRol"))
        && !context.Request.Path.StartsWithSegments("/Login"))
    {
        await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        context.Response.Redirect("/Login/Login");
        return;
    }
    await next();
});

app.UseAuthorization();
app.UseRateLimiter();

app.MapGet("/healthz", () => Results.Text("ok")).AllowAnonymous();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Login}/{id?}");

app.Run();
