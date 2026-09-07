namespace SB.GestionPagos.Application.Dtos.Empleados;

public class ConceptoPagoDto
{
    public string Descripcion { get; set; } = string.Empty;

    public string Formula { get; set; } = string.Empty;

    public decimal Monto { get; set; }
}
