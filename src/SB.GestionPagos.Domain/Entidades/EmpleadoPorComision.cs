using SB.GestionPagos.Domain.Comun;
using SB.GestionPagos.Domain.Excepciones;
using SB.GestionPagos.Domain.ObjetosValor;

namespace SB.GestionPagos.Domain.Entidades;

/// <summary>
/// Empleado remunerado exclusivamente por comision sobre sus ventas.
/// Formula (RF-03): pago = ventasBrutas x tarifaComision.
/// </summary>
public class EmpleadoPorComision : Empleado
{
    public const string CLAVE_TIPO = "PorComision";

    private decimal ventasBrutas;
    private decimal tarifaComision;

    public decimal VentasBrutas
    {
        get => ventasBrutas;
        set => ventasBrutas = ValidarMontoNoNegativo(value, nameof(VentasBrutas));
    }

    /// <summary>Proporcion de comision expresada entre 0 y 1 (por ejemplo 0.06 equivale a 6 %).</summary>
    public decimal TarifaComision
    {
        get => tarifaComision;
        set => tarifaComision = ValidarTarifaComision(value);
    }

    public override string ClaveTipo => CLAVE_TIPO;

    public override string NombreTipo => "Por Comision";

    public override DetallePagoSemanal CalcularPagoSemanal()
    {
        var conceptos = new List<ConceptoPago>
        {
            new ConceptoPago(
                descripcion: "Comision sobre ventas",
                formula: $"{FormateadorFormula.FormatearMoneda(VentasBrutas)} x {FormateadorFormula.FormatearPorcentaje(TarifaComision)}",
                monto: VentasBrutas * TarifaComision)
        };

        return new DetallePagoSemanal(conceptos);
    }

    internal static decimal ValidarTarifaComision(decimal valor)
    {
        if (valor < ConstantesEmpleado.MONTO_MINIMO_PERMITIDO || valor > ConstantesEmpleado.TARIFA_COMISION_MAXIMA)
        {
            throw new ExcepcionReglaDominio(
                $"El campo TarifaComision debe estar entre {ConstantesEmpleado.MONTO_MINIMO_PERMITIDO} y {ConstantesEmpleado.TARIFA_COMISION_MAXIMA}.");
        }

        return valor;
    }
}
