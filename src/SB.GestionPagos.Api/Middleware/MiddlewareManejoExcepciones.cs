using System.Net;
using System.Text.Json;
using SB.GestionPagos.Application.Dtos.Comun;
using SB.GestionPagos.Application.Excepciones;
using SB.GestionPagos.Domain.Excepciones;

namespace SB.GestionPagos.Api.Middleware;

/// <summary>
/// Middleware global de excepciones (RF-09). Traduce cada excepcion conocida al codigo
/// HTTP que le corresponde y devuelve siempre el mismo formato de error, sin exponer
/// detalles internos al cliente.
/// </summary>
public class MiddlewareManejoExcepciones
{
    private const string TIPO_CONTENIDO_JSON = "application/json";
    private const string MENSAJE_ERROR_NO_CONTROLADO =
        "Ocurrio un error inesperado al procesar la solicitud. Comuniquese con el administrador del sistema.";

    private static readonly JsonSerializerOptions OPCIONES_SERIALIZACION = new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly RequestDelegate siguiente;
    private readonly ILogger<MiddlewareManejoExcepciones> registrador;

    public MiddlewareManejoExcepciones(RequestDelegate siguiente, ILogger<MiddlewareManejoExcepciones> registrador)
    {
        this.siguiente = siguiente;
        this.registrador = registrador;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        try
        {
            await siguiente(contexto);
        }
        catch (Exception excepcion)
        {
            await EscribirRespuestaErrorAsync(contexto, excepcion);
        }
    }

    private async Task EscribirRespuestaErrorAsync(HttpContext contexto, Exception excepcion)
    {
        (HttpStatusCode codigoEstado, string mensaje, IDictionary<string, string[]>? errores) = Traducir(excepcion);
        string identificadorCorrelacion = contexto.TraceIdentifier;

        if (codigoEstado == HttpStatusCode.InternalServerError)
        {
            registrador.LogError(
                excepcion,
                "Error no controlado. Correlacion={Correlacion} Ruta={Ruta}",
                identificadorCorrelacion,
                contexto.Request.Path);
        }
        else
        {
            registrador.LogWarning(
                "Solicitud rechazada. Correlacion={Correlacion} Ruta={Ruta} Codigo={Codigo} Mensaje={Mensaje}",
                identificadorCorrelacion,
                contexto.Request.Path,
                (int)codigoEstado,
                mensaje);
        }

        if (contexto.Response.HasStarted)
        {
            return;
        }

        contexto.Response.Clear();
        contexto.Response.StatusCode = (int)codigoEstado;
        contexto.Response.ContentType = TIPO_CONTENIDO_JSON;

        var respuesta = new RespuestaError
        {
            CodigoEstado = (int)codigoEstado,
            Mensaje = mensaje,
            IdentificadorCorrelacion = identificadorCorrelacion,
            Errores = errores
        };

        await contexto.Response.WriteAsync(JsonSerializer.Serialize(respuesta, OPCIONES_SERIALIZACION));
    }

    private static (HttpStatusCode CodigoEstado, string Mensaje, IDictionary<string, string[]>? Errores) Traducir(
        Exception excepcion) => excepcion switch
    {
        ExcepcionValidacion excepcionValidacion =>
            (HttpStatusCode.BadRequest, excepcionValidacion.Message, excepcionValidacion.Errores),
        ExcepcionReglaDominio excepcionDominio =>
            (HttpStatusCode.BadRequest, excepcionDominio.Message, null),
        ExcepcionAutenticacion excepcionAutenticacion =>
            (HttpStatusCode.Unauthorized, excepcionAutenticacion.Message, null),
        ExcepcionRecursoNoEncontrado excepcionNoEncontrado =>
            (HttpStatusCode.NotFound, excepcionNoEncontrado.Message, null),
        ExcepcionConflicto excepcionConflicto =>
            (HttpStatusCode.Conflict, excepcionConflicto.Message, null),
        OperationCanceledException =>
            (HttpStatusCode.BadRequest, "La solicitud fue cancelada por el cliente.", null),
        _ => (HttpStatusCode.InternalServerError, MENSAJE_ERROR_NO_CONTROLADO, null)
    };
}
