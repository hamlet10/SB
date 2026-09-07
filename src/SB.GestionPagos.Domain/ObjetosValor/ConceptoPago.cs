namespace SB.GestionPagos.Domain.ObjetosValor;

/// <summary>
/// Linea del desglose de un pago semanal. Permite que el reporte muestre
/// "el detalle de los calculos segun el tipo de contrato" (RF-06) y no solo el total.
/// </summary>
public sealed class ConceptoPago
{
    public ConceptoPago(string descripcion, string formula, decimal monto)
    {
        Descripcion = descripcion;
        Formula = formula;
        Monto = monto;
    }

    /// <summary>Nombre legible del concepto, por ejemplo "Horas extra".</summary>
    public string Descripcion { get; }

    /// <summary>Representacion textual del calculo aplicado, por ejemplo "8.00 h x RD$ 150.00 x 1.5".</summary>
    public string Formula { get; }

    /// <summary>Monto que aporta este concepto al total del pago semanal.</summary>
    public decimal Monto { get; }
}
