using SB.GestionPagos.Domain.Comun;
using SB.GestionPagos.Domain.ObjetosValor;

namespace SB.GestionPagos.Domain.Entidades;

public class EmpleadoAsalariado : Empleado
{
    public const string CLAVE_TIPO = "Asalariado";

    private decimal salarioSemanal;

    public decimal SalarioSemanal
    {
        get => salarioSemanal;
        set => salarioSemanal = ValidarMontoNoNegativo(value, nameof(SalarioSemanal));
    }

    public override string ClaveTipo => CLAVE_TIPO;

    public override string NombreTipo => "Asalariado";

    public override DetallePagoSemanal CalcularPagoSemanal()
    {
        var conceptos = new List<ConceptoPago>
        {
            new ConceptoPago(
                descripcion: "Salario semanal",
                formula: FormateadorFormula.FormatearMoneda(SalarioSemanal),
                monto: SalarioSemanal)
        };

        return new DetallePagoSemanal(conceptos);
    }
}
