using SB.GestionPagos.Application.Dtos.Reportes;

namespace SB.GestionPagos.Application.Contratos.Servicios;

public interface IServicioReportes
{
    Task<ReporteSemanalDto> GenerarReporteSemanalAsync(FiltroReporteSemanalDto filtro, string nombreUsuario, CancellationToken cancelacion = default);

    Task<(string NombreArchivo, byte[] Contenido)> ExportarReporteSemanalAsync(
        FiltroReporteSemanalDto filtro,
        string nombreUsuario,
        CancellationToken cancelacion = default);
}
