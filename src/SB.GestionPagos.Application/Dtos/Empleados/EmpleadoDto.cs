using SB.GestionPagos.Domain.Enumeraciones;

namespace SB.GestionPagos.Application.Dtos.Empleados;

public class EmpleadoDto
{
    public int Id { get; set; }

    public string ClaveTipo { get; set; } = string.Empty;

    public string NombreTipo { get; set; } = string.Empty;

    public string PrimerNombre { get; set; } = string.Empty;

    public string ApellidoPaterno { get; set; } = string.Empty;

    public string NombreCompleto { get; set; } = string.Empty;

    public string NumeroSeguroSocial { get; set; } = string.Empty;

    public string Departamento { get; set; } = string.Empty;

    public EstadoEmpleado Estado { get; set; }

    public IDictionary<string, decimal> ValoresEspecificos { get; set; } = new Dictionary<string, decimal>();

    public decimal PagoSemanal { get; set; }

    public IReadOnlyList<ConceptoPagoDto> ConceptosPago { get; set; } = new List<ConceptoPagoDto>();

    public DateTime FechaCreacion { get; set; }

    public DateTime FechaActualizacion { get; set; }
}
