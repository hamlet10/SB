using SB.GestionPagos.Domain.Comun;
using SB.GestionPagos.Domain.Excepciones;
using SB.GestionPagos.Domain.ObjetosValor;

namespace SB.GestionPagos.Domain.Entidades;

/// <summary>
/// Empleado remunerado por hora trabajada, con pago de horas extra.
/// Formulas (RF-03):
/// hasta 40 horas -> pago = sueldoPorHora x horasTrabajadas;
/// mas de 40 horas -> pago = (sueldoPorHora x 40) + (sueldoPorHora x 1.5 x (horasTrabajadas - 40)).
/// </summary>
public class EmpleadoPorHoras : Empleado
{
    public const string CLAVE_TIPO = "PorHoras";

    private decimal sueldoPorHora;
    private decimal horasTrabajadas;

    public decimal SueldoPorHora
    {
        get => sueldoPorHora;
        set => sueldoPorHora = ValidarMontoNoNegativo(value, nameof(SueldoPorHora));
    }

    public decimal HorasTrabajadas
    {
        get => horasTrabajadas;
        set => horasTrabajadas = ValidarHorasTrabajadas(value);
    }

    public override string ClaveTipo => CLAVE_TIPO;

    public override string NombreTipo => "Por Horas";

    public override DetallePagoSemanal CalcularPagoSemanal()
    {
        decimal horasRegulares = Math.Min(HorasTrabajadas, ConstantesCalculoPago.HORAS_SEMANALES_REGULARES);
        decimal horasExtra = Math.Max(
            HorasTrabajadas - ConstantesCalculoPago.HORAS_SEMANALES_REGULARES,
            decimal.Zero);

        var conceptos = new List<ConceptoPago>
        {
            new ConceptoPago(
                descripcion: "Horas regulares",
                formula: $"{FormateadorFormula.FormatearNumero(horasRegulares)} h x {FormateadorFormula.FormatearMoneda(SueldoPorHora)}",
                monto: horasRegulares * SueldoPorHora)
        };

        if (horasExtra > decimal.Zero)
        {
            conceptos.Add(new ConceptoPago(
                descripcion: "Horas extra",
                formula: $"{FormateadorFormula.FormatearNumero(horasExtra)} h x {FormateadorFormula.FormatearMoneda(SueldoPorHora)} x {FormateadorFormula.FormatearNumero(ConstantesCalculoPago.FACTOR_HORAS_EXTRA)}",
                monto: horasExtra * SueldoPorHora * ConstantesCalculoPago.FACTOR_HORAS_EXTRA));
        }

        return new DetallePagoSemanal(conceptos);
    }

    private static decimal ValidarHorasTrabajadas(decimal valor)
    {
        if (valor < ConstantesEmpleado.MONTO_MINIMO_PERMITIDO)
        {
            throw new ExcepcionReglaDominio("El campo HorasTrabajadas no puede ser negativo.");
        }

        if (valor > ConstantesEmpleado.HORAS_MAXIMAS_SEMANALES)
        {
            throw new ExcepcionReglaDominio(
                $"El campo HorasTrabajadas no puede exceder {ConstantesEmpleado.HORAS_MAXIMAS_SEMANALES} horas semanales.");
        }

        return valor;
    }
}
