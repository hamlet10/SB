namespace SB.GestionPagos.Domain.Comun;

/// <summary>Limites y valores fijos asociados a la entidad Empleado.</summary>
public static class ConstantesEmpleado
{
    public const int LONGITUD_MAXIMA_NOMBRE = 100;
    public const int LONGITUD_MAXIMA_APELLIDO = 100;
    public const int LONGITUD_MAXIMA_NUMERO_SEGURO_SOCIAL = 20;
    public const int LONGITUD_MAXIMA_DEPARTAMENTO = 100;
    public const int LONGITUD_MAXIMA_CLAVE_TIPO = 50;
    public const decimal MONTO_MINIMO_PERMITIDO = 0m;
    public const decimal HORAS_MAXIMAS_SEMANALES = 168m;
    public const decimal TARIFA_COMISION_MAXIMA = 1m;
}
