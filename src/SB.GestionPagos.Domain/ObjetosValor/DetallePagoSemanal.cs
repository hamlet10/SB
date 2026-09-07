using SB.GestionPagos.Domain.Comun;

namespace SB.GestionPagos.Domain.ObjetosValor;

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

    public IReadOnlyList<ConceptoPago> Conceptos => conceptos;

    public decimal Total { get; }
}
