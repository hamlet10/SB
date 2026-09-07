using SB.GestionPagos.Domain.Entidades;

namespace SB.GestionPagos.Application.Contratos.Repositorios;

public interface IRepositorioEntidadesGubernamentales
{
    Task<IReadOnlyList<EntidadGubernamental>> ListarTodasAsync(CancellationToken cancelacion = default);

    Task<EntidadGubernamental?> ObtenerPorIdAsync(int identificador, CancellationToken cancelacion = default);

    Task<EntidadGubernamental> AgregarAsync(EntidadGubernamental entidad, CancellationToken cancelacion = default);

    Task ActualizarAsync(EntidadGubernamental entidad, CancellationToken cancelacion = default);

    Task EliminarAsync(int identificador, CancellationToken cancelacion = default);

    Task<bool> ExisteNombreAsync(string nombre, int? identificadorExcluido, CancellationToken cancelacion = default);
}
