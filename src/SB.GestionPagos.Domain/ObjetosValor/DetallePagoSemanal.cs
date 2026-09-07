using SB.GestionPagos.Domain.Comun;

namespace SB.GestionPagos.Domain.ObjetosValor;

/// <summary>
/// Resultado del calculo de pago de un empleado: total y desglose por conceptos.
/// Es un objeto de valor inmutable producido por la propia entidad Empleado.
/// </summary>
public sealed class DetallePagoSemanal
{
    private readonly List<ConceptoPago> conceptos;

    public DetallePagoSemanal(IEnumerable<ConceptoPago> conceptos)
    {
        this.conceptos = conceptos.ToList();
        Total = Math.Round(
            this.conceptos.Sum(concepto => concepto.Monto),
            ConstantesCalculoPago.DECIMALES_MONTO_MONETARIO,
            MidpointRounding.AwayFromZero);
    }

    /// <summary>Conceptos que componen el pago, en orden de calculo.</summary>
    public IReadOnlyList<ConceptoPago> Conceptos => conceptos;

    /// <summary>Monto total a pagar en la semana.</summary>
    public decimal Total { get; }
}
