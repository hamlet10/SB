using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SB.GestionPagos.Application.Contratos.Servicios;
using SB.GestionPagos.Application.Dtos.Reportes;
using SB.GestionPagos.Application.Comun;

namespace SB.GestionPagos.Api.Controllers;

[Authorize(Roles = ConstantesSeguridad.ROL_ADMINISTRADOR)]
public class ReportesController : ControladorBase
{
    private const string TIPO_CONTENIDO_CSV = "text/csv";

    private readonly IServicioReportes servicioReportes;

    public ReportesController(IServicioReportes servicioReportes)
    {
        this.servicioReportes = servicioReportes;
    }

    [HttpGet("semanal")]
    [ProducesResponseType(typeof(ReporteSemanalDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ReporteSemanalDto>> GenerarReporteSemanalAsync(
        [FromQuery] FiltroReporteSemanalDto filtro,
        CancellationToken cancelacion)
    {
        ReporteSemanalDto reporte = await servicioReportes.GenerarReporteSemanalAsync(filtro, ObtenerNombreUsuario(), cancelacion);
        return Ok(reporte);
    }

    [HttpGet("semanal/exportar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ExportarReporteSemanalAsync(
        [FromQuery] FiltroReporteSemanalDto filtro,
        CancellationToken cancelacion)
    {
        (string nombreArchivo, byte[] contenido) =
            await servicioReportes.ExportarReporteSemanalAsync(filtro, ObtenerNombreUsuario(), cancelacion);

        return File(contenido, TIPO_CONTENIDO_CSV, nombreArchivo);
    }

    // El controlador exige rol de administrador, asi que siempre hay usuario autenticado.
    // "desconocido" solo cubre un token sin ese claim, sin tumbar la peticion con un 500.
    private string ObtenerNombreUsuario() =>
        User.FindFirst(ConstantesSeguridad.CLAIM_NOMBRE_USUARIO)?.Value ?? "desconocido";
}
