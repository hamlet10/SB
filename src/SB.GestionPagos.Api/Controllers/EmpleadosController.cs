using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SB.GestionPagos.Application.Comun;
using SB.GestionPagos.Application.Contratos.Servicios;
using SB.GestionPagos.Application.Dtos.Comun;
using SB.GestionPagos.Application.Dtos.Empleados;

namespace SB.GestionPagos.Api.Controllers;

/// <summary>
/// Mantenimiento de empleados (RF-01). La consulta esta disponible para cualquier
/// usuario autenticado; la creacion, actualizacion y baja requieren rol Administrador.
/// </summary>
[Authorize]
public class EmpleadosController : ControladorBase
{
    private readonly IServicioEmpleados servicioEmpleados;

    public EmpleadosController(IServicioEmpleados servicioEmpleados)
    {
        this.servicioEmpleados = servicioEmpleados;
    }

    /// <summary>Lista los empleados aplicando los filtros por nombre, departamento y estado (RF-04).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ResultadoPaginado<EmpleadoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ResultadoPaginado<EmpleadoDto>>> ListarAsync(
        [FromQuery] FiltroEmpleadosDto filtro,
        CancellationToken cancelacion)
    {
        ResultadoPaginado<EmpleadoDto> resultado = await servicioEmpleados.ListarAsync(filtro, cancelacion);
        return Ok(resultado);
    }

    /// <summary>Lista los departamentos existentes, para alimentar el filtro de la interfaz.</summary>
    [HttpGet("departamentos")]
    [ProducesResponseType(typeof(IReadOnlyList<string>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<string>>> ListarDepartamentosAsync(CancellationToken cancelacion)
    {
        IReadOnlyList<string> departamentos = await servicioEmpleados.ListarDepartamentosAsync(cancelacion);
        return Ok(departamentos);
    }

    /// <summary>Obtiene un empleado y su pago semanal calculado.</summary>
    [HttpGet("{identificador:int}")]
    [ProducesResponseType(typeof(EmpleadoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmpleadoDto>> ObtenerPorIdAsync(int identificador, CancellationToken cancelacion)
    {
        EmpleadoDto empleado = await servicioEmpleados.ObtenerPorIdAsync(identificador, cancelacion);
        return Ok(empleado);
    }

    /// <summary>Registra un empleado nuevo.</summary>
    [Authorize(Roles = ConstantesSeguridad.ROL_ADMINISTRADOR)]
    [HttpPost]
    [ProducesResponseType(typeof(EmpleadoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EmpleadoDto>> CrearAsync(
        [FromBody] SolicitudEmpleadoDto solicitud,
        CancellationToken cancelacion)
    {
        EmpleadoDto empleado = await servicioEmpleados.CrearAsync(solicitud, cancelacion);
        return CreatedAtAction(nameof(ObtenerPorIdAsync), new { identificador = empleado.Id }, empleado);
    }

    /// <summary>Actualiza los datos de un empleado y recalcula su pago semanal (RF-01).</summary>
    [Authorize(Roles = ConstantesSeguridad.ROL_ADMINISTRADOR)]
    [HttpPut("{identificador:int}")]
    [ProducesResponseType(typeof(EmpleadoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmpleadoDto>> ActualizarAsync(
        int identificador,
        [FromBody] SolicitudEmpleadoDto solicitud,
        CancellationToken cancelacion)
    {
        EmpleadoDto empleado = await servicioEmpleados.ActualizarAsync(identificador, solicitud, cancelacion);
        return Ok(empleado);
    }

    /// <summary>Da de baja un empleado.</summary>
    [Authorize(Roles = ConstantesSeguridad.ROL_ADMINISTRADOR)]
    [HttpDelete("{identificador:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(RespuestaError), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EliminarAsync(int identificador, CancellationToken cancelacion)
    {
        await servicioEmpleados.EliminarAsync(identificador, cancelacion);
        return NoContent();
    }
}
