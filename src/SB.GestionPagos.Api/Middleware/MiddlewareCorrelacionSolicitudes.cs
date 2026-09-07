using Serilog.Context;

namespace SB.GestionPagos.Api.Middleware;

/// <summary>
/// Asocia un identificador de correlacion a cada solicitud y lo agrega tanto al
/// contexto de Serilog como a la cabecera de respuesta. Permite reconstruir la traza
/// completa de una peticion en los archivos de log (RNF-07).
/// </summary>
public class MiddlewareCorrelacionSolicitudes
{
    public const string NOMBRE_CABECERA_CORRELACION = "X-Identificador-Correlacion";
    private const string NOMBRE_PROPIEDAD_CORRELACION = "IdentificadorCorrelacion";

    private readonly RequestDelegate siguiente;

    public MiddlewareCorrelacionSolicitudes(RequestDelegate siguiente)
    {
        this.siguiente = siguiente;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        string identificadorCorrelacion = ObtenerIdentificadorCorrelacion(contexto);
        contexto.TraceIdentifier = identificadorCorrelacion;

        contexto.Response.OnStarting(() =>
        {
            contexto.Response.Headers[NOMBRE_CABECERA_CORRELACION] = identificadorCorrelacion;
            return Task.CompletedTask;
        });

        using (LogContext.PushProperty(NOMBRE_PROPIEDAD_CORRELACION, identificadorCorrelacion))
        {
            await siguiente(contexto);
        }
    }

    private static string ObtenerIdentificadorCorrelacion(HttpContext contexto)
    {
        if (contexto.Request.Headers.TryGetValue(NOMBRE_CABECERA_CORRELACION, out var valorCabecera)
            && !string.IsNullOrWhiteSpace(valorCabecera))
        {
            return valorCabecera.ToString();
        }

        return contexto.TraceIdentifier;
    }
}
