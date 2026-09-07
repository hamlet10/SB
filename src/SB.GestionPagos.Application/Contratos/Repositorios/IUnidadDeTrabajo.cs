namespace SB.GestionPagos.Application.Contratos.Repositorios;

public interface IUnidadDeTrabajo
{
    Task<int> GuardarCambiosAsync(CancellationToken cancelacion = default);
}
