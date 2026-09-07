using SB.GestionPagos.Application.Dtos.Empleados;

namespace SB.GestionPagos.Application.Dtos.Reportes;

/// <summary>Fila del reporte semanal: un empleado con el detalle de su calculo (RF-06).</summary>
public class LineaReporteSemanalDto
{
    public int IdentificadorEmpleado { get; set; }

    public string NombreCompleto { get; set; } = string.Empty;

    public string NumeroSeguroSocial { get; set; } = string.Empty;

    public string Departamento { get; set; } = string.Empty;

    public string ClaveTipo { get; set; } = string.Empty;

    public string NombreTipo { get; set; } = string.Empty;

    public IReadOnlyList<ConceptoPagoDto> ConceptosPago { get; set; } = new List<ConceptoPagoDto>();

    public decimal PagoSemanal { get; set; }
}
