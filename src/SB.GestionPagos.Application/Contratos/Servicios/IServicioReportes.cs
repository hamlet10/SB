using SB.GestionPagos.Application.Dtos.Reportes;

namespace SB.GestionPagos.Application.Contratos.Servicios;

/// <summary>Generacion del reporte semanal de pagos (RF-06).</summary>
public interface IServicioReportes
{
    Task<ReporteSemanalDto> GenerarReporteSemanalAsync(FiltroReporteSemanalDto filtro, CancellationToken cancelacion = default);

    /// <summary>Exporta el reporte a un archivo de valores separados por comas.</summary>
    Task<(string NombreArchivo, byte[] Contenido)> ExportarReporteSemanalAsync(
        FiltroReporteSemanalDto filtro,
        CancellationToken cancelacion = default);
}
