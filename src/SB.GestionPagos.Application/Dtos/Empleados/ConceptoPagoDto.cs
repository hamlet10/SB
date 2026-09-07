namespace SB.GestionPagos.Application.Dtos.Empleados;

/// <summary>Linea del desglose del pago semanal expuesta por la API (RF-06).</summary>
public class ConceptoPagoDto
{
    public string Descripcion { get; set; } = string.Empty;

    public string Formula { get; set; } = string.Empty;

    public decimal Monto { get; set; }
}
