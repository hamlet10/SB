namespace SB.GestionPagos.Domain.Comun;

/// <summary>
/// Constantes de negocio utilizadas en el calculo del pago semanal.
/// Cumple la regla de nomenclatura "no usar numeros magicos": todo valor
/// literal de las formulas de calculo esta declarado aqui con nombre propio.
/// </summary>
public static class ConstantesCalculoPago
{
    /// <summary>Cantidad de horas semanales que se pagan a tarifa regular.</summary>
    public const decimal HORAS_SEMANALES_REGULARES = 40m;

    /// <summary>Factor aplicado al sueldo por hora para las horas que exceden la jornada regular.</summary>
    public const decimal FACTOR_HORAS_EXTRA = 1.5m;

    /// <summary>Porcentaje de bono que recibe el empleado asalariado por comision sobre su salario base.</summary>
    public const decimal PORCENTAJE_BONO_SALARIO_BASE = 0.10m;

    /// <summary>Cantidad de decimales a la que se redondea todo monto monetario.</summary>
    public const int DECIMALES_MONTO_MONETARIO = 2;
}
