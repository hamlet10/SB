using SB.GestionPagos.Application.Dtos.Reportes;

namespace SB.GestionPagos.Application.Contratos.Servicios;

public interface IServicioReportes
{
    Task<ReporteSemanalDto> GenerarReporteSemanalAsync(FiltroReporteSemanalDto filtro, CancellationToken cancelacion = default);

    Task<(string NombreArchivo, byte[] Contenido)> ExportarReporteSemanalAsync(
        FiltroReporteSemanalDto filtro,
        CancellationToken cancelacion = default);
}
