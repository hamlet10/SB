using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SB.GestionPagos.Application.Contratos.Servicios;
using SB.GestionPagos.Application.Dtos.Reportes;

namespace SB.GestionPagos.Api.Controllers;

/// <summary>Reporte semanal de pagos con el desglose por tipo de contrato (RF-06).</summary>
[Authorize]
public class ReportesController : ControladorBase
{
    private const string TIPO_CONTENIDO_CSV = "text/csv";

    private readonly IServicioReportes servicioReportes;

    public ReportesController(IServicioReportes servicioReportes)
    {
        this.servicioReportes = servicioReportes;
    }

    /// <summary>Genera el reporte semanal con el detalle del calculo de cada empleado.</summary>
    [HttpGet("semanal")]
    [ProducesResponseType(typeof(ReporteSemanalDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ReporteSemanalDto>> GenerarReporteSemanalAsync(
        [FromQuery] FiltroReporteSemanalDto filtro,
        CancellationToken cancelacion)
    {
        ReporteSemanalDto reporte = await servicioReportes.GenerarReporteSemanalAsync(filtro, cancelacion);
        return Ok(reporte);
    }

    /// <summary>Descarga el reporte semanal como archivo de valores separados por comas.</summary>
    [HttpGet("semanal/exportar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ExportarReporteSemanalAsync(
        [FromQuery] FiltroReporteSemanalDto filtro,
        CancellationToken cancelacion)
    {
        (string nombreArchivo, byte[] contenido) =
            await servicioReportes.ExportarReporteSemanalAsync(filtro, cancelacion);

        return File(contenido, TIPO_CONTENIDO_CSV, nombreArchivo);
    }
}
