using SB.GestionPagos.Domain.Enumeraciones;

namespace SB.GestionPagos.Application.Dtos.Reportes;

public class FiltroReporteSemanalDto
{
    public DateTime? FechaReferencia { get; set; }

    public string? Departamento { get; set; }

    public EstadoEmpleado? Estado { get; set; } = EstadoEmpleado.Activo;

    public string? ClaveTipo { get; set; }
}
