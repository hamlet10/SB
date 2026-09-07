namespace SB.GestionPagos.Services.TiposEmpleado;

/// <summary>
/// Claves publicas de los campos especificos de cada tipo de empleado.
/// Son el contrato entre la API y el frontend para los valores dinamicos.
/// </summary>
public static class ClavesCamposEmpleado
{
    public const string SALARIO_SEMANAL = "salarioSemanal";
    public const string SUELDO_POR_HORA = "sueldoPorHora";
    public const string HORAS_TRABAJADAS = "horasTrabajadas";
    public const string VENTAS_BRUTAS = "ventasBrutas";
    public const string TARIFA_COMISION = "tarifaComision";
    public const string SALARIO_BASE = "salarioBase";
}
