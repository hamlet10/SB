namespace SB.GestionPagos.Application.Dtos.Reportes;

public class ReporteSemanalDto
{
    public DateTime FechaInicioSemana { get; set; }

    public DateTime FechaFinSemana { get; set; }

    public DateTime FechaGeneracion { get; set; }

    public int CantidadEmpleados { get; set; }

    public decimal TotalGeneral { get; set; }

    public IReadOnlyList<ResumenTipoEmpleadoDto> ResumenPorTipo { get; set; } = new List<ResumenTipoEmpleadoDto>();

    public IReadOnlyList<LineaReporteSemanalDto> Lineas { get; set; } = new List<LineaReporteSemanalDto>();
}
