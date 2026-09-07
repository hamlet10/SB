using Microsoft.AspNetCore.Mvc;
using SB.GestionPagos.Application.Dtos.Comun;

namespace SB.GestionPagos.Api.Configuracion;

/// <summary>
/// Unifica el formato de los errores de validacion del enlace de modelos con el
/// formato que produce el middleware global de excepciones (RF-09).
/// </summary>
public static class ConfiguracionValidacion
{
    private const string MENSAJE_VALIDACION = "Los datos enviados no son validos.";

    public static IServiceCollection AgregarValidacionUniforme(this IServiceCollection servicios)
    {
        servicios.Configure<ApiBehaviorOptions>(opciones =>
        {
            opciones.InvalidModelStateResponseFactory = contexto =>
            {
                Dictionary<string, string[]> errores = contexto.ModelState
                    .Where(entrada => entrada.Value is not null && entrada.Value.Errors.Count > 0)
                    .ToDictionary(
                        entrada => entrada.Key,
                        entrada => entrada.Value!.Errors.Select(error => error.ErrorMessage).ToArray());

                var respuesta = new RespuestaError
                {
                    CodigoEstado = StatusCodes.Status400BadRequest,
                    Mensaje = MENSAJE_VALIDACION,
                    IdentificadorCorrelacion = contexto.HttpContext.TraceIdentifier,
                    Errores = errores
                };

                return new BadRequestObjectResult(respuesta);
            };
        });

        return servicios;
    }
}
