using System.Text.Json.Serialization;
using SB.GestionPagos.Api.Configuracion;
using SB.GestionPagos.Api.Middleware;
using SB.GestionPagos.Infrastructure;
using SB.GestionPagos.Infrastructure.Persistencia;
using SB.GestionPagos.Services;
using Serilog;

namespace SB.GestionPagos.Api;

/// <summary>
/// Punto de entrada y raiz de composicion de la solucion. Aqui, y solo aqui, se
/// conocen todas las capas: la Infraestructura y los Servicios se enlazan con los
/// contratos declarados en la capa de Aplicacion.
/// </summary>
public class Program
{
    private const string NOMBRE_POLITICA_CORS = "PoliticaAplicacionWeb";
    private const string CLAVE_ORIGENES_PERMITIDOS = "OrigenesPermitidos";
    private const string RUTA_SWAGGER = "swagger/v1/swagger.json";
    private const string TITULO_SWAGGER = "SB - Gestion de Pagos v1";

    public static async Task Main(string[] argumentos)
    {
        WebApplicationBuilder constructor = WebApplication.CreateBuilder(argumentos);

        // Serilog se configura desde AppSettings.json para poder cambiar destinos y
        // niveles sin recompilar (RF-08).
        constructor.Host.UseSerilog((contexto, configuracionRegistro) =>
            configuracionRegistro.ReadFrom.Configuration(contexto.Configuration));

        ConfigurarServicios(constructor);

        WebApplication aplicacion = constructor.Build();

        await InicializarBaseDatosAsync(aplicacion);
        ConfigurarCanalizacion(aplicacion);

        await aplicacion.RunAsync();
    }

    private static void ConfigurarServicios(WebApplicationBuilder constructor)
    {
        constructor.Services
            .AddControllers(opciones =>
            {
                // Conserva el sufijo Async en el nombre de las acciones para que
                // CreatedAtAction pueda resolver la ruta con nameof.
                opciones.SuppressAsyncSuffixInActionNames = false;
            })
            .AddJsonOptions(opciones =>
            {
                opciones.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

        constructor.Services.AgregarValidacionUniforme();
        constructor.Services.AgregarDocumentacionApi();
        constructor.Services.AgregarAutenticacionPorToken(constructor.Configuration);

        constructor.Services.AgregarCapaInfraestructura(constructor.Configuration);
        constructor.Services.AgregarCapaServicios();

        string[] origenesPermitidos = constructor.Configuration
            .GetSection(CLAVE_ORIGENES_PERMITIDOS)
            .Get<string[]>() ?? Array.Empty<string>();

        constructor.Services.AddCors(opciones =>
            opciones.AddPolicy(NOMBRE_POLITICA_CORS, politica => politica
                .WithOrigins(origenesPermitidos)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .WithExposedHeaders(MiddlewareCorrelacionSolicitudes.NOMBRE_CABECERA_CORRELACION)));
    }

    private static void ConfigurarCanalizacion(WebApplication aplicacion)
    {
        aplicacion.UseMiddleware<MiddlewareCorrelacionSolicitudes>();
        aplicacion.UseMiddleware<MiddlewareManejoExcepciones>();

        // Registro automatico de cada solicitud atendida, con ruta, codigo y duracion.
        aplicacion.UseSerilogRequestLogging();

        aplicacion.UseSwagger();
        aplicacion.UseSwaggerUI(opciones => opciones.SwaggerEndpoint(RUTA_SWAGGER, TITULO_SWAGGER));

        aplicacion.UseCors(NOMBRE_POLITICA_CORS);

        aplicacion.UseAuthentication();
        aplicacion.UseAuthorization();

        aplicacion.MapControllers();
    }

    /// <summary>Aplica el esquema y siembra los datos iniciales al arrancar.</summary>
    private static async Task InicializarBaseDatosAsync(WebApplication aplicacion)
    {
        using IServiceScope alcance = aplicacion.Services.CreateScope();

        var inicializador = alcance.ServiceProvider.GetRequiredService<InicializadorBaseDatos>();
        var registrador = alcance.ServiceProvider.GetRequiredService<ILogger<Program>>();

        try
        {
            await inicializador.InicializarAsync();
        }
        catch (Exception excepcion)
        {
            registrador.LogError(excepcion, "Fallo la inicializacion de la base de datos.");
            throw;
        }
    }
}
