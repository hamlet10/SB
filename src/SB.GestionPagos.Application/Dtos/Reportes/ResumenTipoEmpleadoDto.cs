namespace SB.GestionPagos.Application.Dtos.Reportes;

/// <summary>Totalizacion del reporte por tipo de contrato.</summary>
public class ResumenTipoEmpleadoDto
{
    public string ClaveTipo { get; set; } = string.Empty;

    public string NombreTipo { get; set; } = string.Empty;

    public int CantidadEmpleados { get; set; }

    public decimal TotalPagado { get; set; }
}
