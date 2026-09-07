namespace SB.GestionPagos.Application.Dtos.TiposEmpleado;

/// <summary>
/// Naturaleza de un campo especifico de un tipo de empleado.
/// El frontend usa este valor para decidir como renderizar y formatear el control.
/// </summary>
public enum ClaseCampo
{
    Moneda = 0,
    Cantidad = 1,
    Porcentaje = 2
}
