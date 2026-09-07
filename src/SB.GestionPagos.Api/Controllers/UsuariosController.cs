using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SB.GestionPagos.Application.Comun;
using SB.GestionPagos.Application.Contratos.Servicios;
using SB.GestionPagos.Application.Dtos.Autenticacion;
using SB.GestionPagos.Application.Dtos.Comun;

namespace SB.GestionPagos.Api.Controllers;

/// <summary>
/// Gestion de usuarios y roles (RF-05). Todas las operaciones estan restringidas
/// al rol Administrador.
/// </summary>
[Authorize(Roles = ConstantesSeguridad.ROL_ADMINISTRADOR)]
public class UsuariosController : ControladorBase
{
    private readonly IServicioUsuarios servicioUsuarios;

    public UsuariosController(IServicioUsuarios servicioUsuarios)
    {
        this.servicioUsuarios = servicioUsuarios;
    }

    /// <summary>Lista los usuarios registrados.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<UsuarioDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<UsuarioDto>>> ListarAsync(CancellationToken cancelacion)
    {
        IReadOnlyList<UsuarioDto> usuarios = await servicioUsuarios.ListarAsync(cancelacion);
        return Ok(usuarios);
    }

    /// <summary>Obtiene un usuario por su identificador.</summary>
    [HttpGet("{identificador:int}")]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UsuarioDto>> ObtenerPorIdAsync(int identificador, CancellationToken cancelacion)
    {
        UsuarioDto usuario = await servicioUsuarios.ObtenerPorIdAsync(identificador, cancelacion);
        return Ok(usuario);
    }

    /// <summary>Crea un usuario con el rol indicado.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UsuarioDto>> CrearAsync(
        [FromBody] SolicitudUsuarioDto solicitud,
        CancellationToken cancelacion)
    {
        UsuarioDto usuario = await servicioUsuarios.CrearAsync(solicitud, cancelacion);
        return CreatedAtAction(nameof(ObtenerPorIdAsync), new { identificador = usuario.Id }, usuario);
    }

    /// <summary>Actualiza un usuario. La contrasena solo se cambia si viene informada.</summary>
    [HttpPut("{identificador:int}")]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UsuarioDto>> ActualizarAsync(
        int identificador,
        [FromBody] SolicitudUsuarioDto solicitud,
        CancellationToken cancelacion)
    {
        UsuarioDto usuario = await servicioUsuarios.ActualizarAsync(identificador, solicitud, cancelacion);
        return Ok(usuario);
    }

    /// <summary>Elimina un usuario.</summary>
    [HttpDelete("{identificador:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EliminarAsync(int identificador, CancellationToken cancelacion)
    {
        await servicioUsuarios.EliminarAsync(identificador, cancelacion);
        return NoContent();
    }
}
