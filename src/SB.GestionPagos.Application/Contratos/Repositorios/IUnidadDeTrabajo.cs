namespace SB.GestionPagos.Application.Contratos.Repositorios;

/// <summary>
/// Unidad de trabajo: confirma en una sola transaccion los cambios acumulados
/// por los repositorios relacionales.
/// </summary>
public interface IUnidadDeTrabajo
{
    Task<int> GuardarCambiosAsync(CancellationToken cancelacion = default);
}
