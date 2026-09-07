using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SB.GestionPagos.Application.Comun;
using SB.GestionPagos.Application.Contratos.Servicios;
using SB.GestionPagos.Application.Dtos.Autenticacion;
using SB.GestionPagos.Application.Dtos.Comun;

namespace SB.GestionPagos.Api.Controllers;

[AllowAnonymous]
public class AutenticacionController : ControladorBase
{
    private readonly IServicioAutenticacion servicioAutenticacion;

    public AutenticacionController(IServicioAutenticacion servicioAutenticacion)
    {
        this.servicioAutenticacion = servicioAutenticacion;
    }

    [HttpPost("iniciar-sesion")]
    [ProducesResponseType(typeof(RespuestaInicioSesionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<RespuestaInicioSesionDto>> IniciarSesionAsync(
        [FromBody] SolicitudInicioSesionDto solicitud,
        CancellationToken cancelacion)
    {
        RespuestaInicioSesionDto respuesta = await servicioAutenticacion.IniciarSesionAsync(solicitud, cancelacion);
        return Ok(respuesta);
    }

    [Authorize]
    [HttpGet("perfil")]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<object> ObtenerPerfil()
    {
        return Ok(new
        {
            NombreUsuario = User.FindFirst(ConstantesSeguridad.CLAIM_NOMBRE_USUARIO)?.Value,
            NombreCompleto = User.FindFirst(ConstantesSeguridad.CLAIM_NOMBRE_COMPLETO)?.Value,
            Rol = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value
        });
    }
}
