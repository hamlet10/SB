namespace SB.GestionPagos.Domain.ObjetosValor;

public sealed class ConceptoPago
{
    public ConceptoPago(string descripcion, string formula, decimal monto)
    {
        Descripcion = descripcion;
        Formula = formula;
        Monto = monto;
    }

    public string Descripcion { get; }

    public string Formula { get; }

    public decimal Monto { get; }
}
