using SB.GestionPagos.Domain.Comun;
using SB.GestionPagos.Domain.ObjetosValor;

namespace SB.GestionPagos.Domain.Entidades;

/// <summary>
/// Empleado con salario base mas comision, con un bono adicional sobre el salario base.
/// Formula (RF-03): pago = (ventasBrutas x tarifaComision) + salarioBase + (salarioBase x 0.10).
/// </summary>
public class EmpleadoAsalariadoPorComision : Empleado
{
    public const string CLAVE_TIPO = "AsalariadoPorComision";

    private decimal ventasBrutas;
    private decimal tarifaComision;
    private decimal salarioBase;

    public decimal VentasBrutas
    {
        get => ventasBrutas;
        set => ventasBrutas = ValidarMontoNoNegativo(value, nameof(VentasBrutas));
    }

    public decimal TarifaComision
    {
        get => tarifaComision;
        set => tarifaComision = EmpleadoPorComision.ValidarTarifaComision(value);
    }

    public decimal SalarioBase
    {
        get => salarioBase;
        set => salarioBase = ValidarMontoNoNegativo(value, nameof(SalarioBase));
    }

    public override string ClaveTipo => CLAVE_TIPO;

    public override string NombreTipo => "Asalariado por Comision";

    public override DetallePagoSemanal CalcularPagoSemanal()
    {
        var conceptos = new List<ConceptoPago>
        {
            new ConceptoPago(
                descripcion: "Comision sobre ventas",
                formula: $"{FormateadorFormula.FormatearMoneda(VentasBrutas)} x {FormateadorFormula.FormatearPorcentaje(TarifaComision)}",
                monto: VentasBrutas * TarifaComision),
            new ConceptoPago(
                descripcion: "Salario base",
                formula: FormateadorFormula.FormatearMoneda(SalarioBase),
                monto: SalarioBase),
            new ConceptoPago(
                descripcion: "Bono sobre salario base",
                formula: $"{FormateadorFormula.FormatearMoneda(SalarioBase)} x {FormateadorFormula.FormatearPorcentaje(ConstantesCalculoPago.PORCENTAJE_BONO_SALARIO_BASE)}",
                monto: SalarioBase * ConstantesCalculoPago.PORCENTAJE_BONO_SALARIO_BASE)
        };

        return new DetallePagoSemanal(conceptos);
    }
}
