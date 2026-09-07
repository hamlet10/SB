using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SB.GestionPagos.Application.Comun;
using SB.GestionPagos.Application.Contratos.Servicios;
using SB.GestionPagos.Application.Dtos.Comun;
using SB.GestionPagos.Application.Dtos.EntidadesGubernamentales;

namespace SB.GestionPagos.Api.Controllers;

/// <summary>
/// Mantenimiento del listado de entidades gubernamentales de la Republica Dominicana (RF-07).
/// Su almacen es un archivo de texto plano ubicado dentro del propio proyecto.
/// </summary>
[Authorize]
[Route("api/entidades-gubernamentales")]
public class EntidadesGubernamentalesController : ControladorBase
{
    private readonly IServicioEntidadesGubernamentales servicioEntidades;

    public EntidadesGubernamentalesController(IServicioEntidadesGubernamentales servicioEntidades)
    {
        this.servicioEntidades = servicioEntidades;
    }

    /// <summary>Lista las entidades gubernamentales con filtros y paginacion.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ResultadoPaginado<EntidadGubernamentalDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ResultadoPaginado<EntidadGubernamentalDto>>> ListarAsync(
        [FromQuery] FiltroEntidadesGubernamentalesDto filtro,
        CancellationToken cancelacion)
    {
        ResultadoPaginado<EntidadGubernamentalDto> resultado = await servicioEntidades.ListarAsync(filtro, cancelacion);
        return Ok(resultado);
    }

    /// <summary>Devuelve los catalogos de apoyo para los filtros de la interfaz.</summary>
    [HttpGet("catalogos")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenerCatalogosAsync(CancellationToken cancelacion)
    {
        IReadOnlyList<string> categorias = await servicioEntidades.ListarCategoriasAsync(cancelacion);
        IReadOnlyList<string> poderesDelEstado = await servicioEntidades.ListarPoderesDelEstadoAsync(cancelacion);
        IReadOnlyList<string> sectores = await servicioEntidades.ListarSectoresAsync(cancelacion);

        return Ok(new
        {
            Categorias = categorias,
            PoderesDelEstado = poderesDelEstado,
            Sectores = sectores
        });
    }

    /// <summary>Obtiene una entidad gubernamental por su identificador.</summary>
    [HttpGet("{identificador:int}")]
    [ProducesResponseType(typeof(EntidadGubernamentalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EntidadGubernamentalDto>> ObtenerPorIdAsync(
        int identificador,
        CancellationToken cancelacion)
    {
        EntidadGubernamentalDto entidad = await servicioEntidades.ObtenerPorIdAsync(identificador, cancelacion);
        return Ok(entidad);
    }

    /// <summary>Agrega una entidad gubernamental al archivo de texto plano.</summary>
    [Authorize(Roles = ConstantesSeguridad.ROL_ADMINISTRADOR)]
    [HttpPost]
    [ProducesResponseType(typeof(EntidadGubernamentalDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EntidadGubernamentalDto>> CrearAsync(
        [FromBody] SolicitudEntidadGubernamentalDto solicitud,
        CancellationToken cancelacion)
    {
        EntidadGubernamentalDto entidad = await servicioEntidades.CrearAsync(solicitud, cancelacion);
        return CreatedAtAction(nameof(ObtenerPorIdAsync), new { identificador = entidad.Id }, entidad);
    }

    /// <summary>Actualiza una entidad gubernamental existente.</summary>
    [Authorize(Roles = ConstantesSeguridad.ROL_ADMINISTRADOR)]
    [HttpPut("{identificador:int}")]
    [ProducesResponseType(typeof(EntidadGubernamentalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EntidadGubernamentalDto>> ActualizarAsync(
        int identificador,
        [FromBody] SolicitudEntidadGubernamentalDto solicitud,
        CancellationToken cancelacion)
    {
        EntidadGubernamentalDto entidad = await servicioEntidades.ActualizarAsync(identificador, solicitud, cancelacion);
        return Ok(entidad);
    }

    /// <summary>Elimina una entidad gubernamental del archivo de texto plano.</summary>
    [Authorize(Roles = ConstantesSeguridad.ROL_ADMINISTRADOR)]
    [HttpDelete("{identificador:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EliminarAsync(int identificador, CancellationToken cancelacion)
    {
        await servicioEntidades.EliminarAsync(identificador, cancelacion);
        return NoContent();
    }
}
