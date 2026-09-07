using SB.GestionPagos.Domain.Entidades;

namespace SB.GestionPagos.Application.Contratos.Repositorios;

public interface IRepositorioUsuarios
{
    Task<Usuario?> ObtenerPorIdAsync(int identificador, CancellationToken cancelacion = default);

    Task<Usuario?> ObtenerPorNombreUsuarioAsync(string nombreUsuario, CancellationToken cancelacion = default);

    Task<IReadOnlyList<Usuario>> ListarAsync(CancellationToken cancelacion = default);

    Task<bool> ExisteNombreUsuarioAsync(string nombreUsuario, int? identificadorExcluido, CancellationToken cancelacion = default);

    Task AgregarAsync(Usuario usuario, CancellationToken cancelacion = default);

    void Actualizar(Usuario usuario);

    void Eliminar(Usuario usuario);
}
