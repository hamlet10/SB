using Microsoft.EntityFrameworkCore;
using SB.GestionPagos.Application.Contratos.Repositorios;
using SB.GestionPagos.Domain.Entidades;

namespace SB.GestionPagos.Infrastructure.Persistencia.Repositorios;

/// <summary>Implementacion del repositorio de usuarios sobre Entity Framework Core.</summary>
public class RepositorioUsuarios : IRepositorioUsuarios
{
    private readonly ContextoBaseDatos contexto;

    public RepositorioUsuarios(ContextoBaseDatos contexto)
    {
        this.contexto = contexto;
    }

    public async Task<Usuario?> ObtenerPorIdAsync(int identificador, CancellationToken cancelacion = default) =>
        await contexto.Usuarios.FirstOrDefaultAsync(usuario => usuario.Id == identificador, cancelacion);

    public async Task<Usuario?> ObtenerPorNombreUsuarioAsync(string nombreUsuario, CancellationToken cancelacion = default)
    {
        string nombreNormalizado = nombreUsuario.Trim();
        return await contexto.Usuarios.FirstOrDefaultAsync(
            usuario => usuario.NombreUsuario == nombreNormalizado,
            cancelacion);
    }

    public async Task<IReadOnlyList<Usuario>> ListarAsync(CancellationToken cancelacion = default) =>
        await contexto.Usuarios
            .AsNoTracking()
            .OrderBy(usuario => usuario.NombreUsuario)
            .ToListAsync(cancelacion);

    public async Task<bool> ExisteNombreUsuarioAsync(
        string nombreUsuario,
        int? identificadorExcluido,
        CancellationToken cancelacion = default)
    {
        string nombreNormalizado = nombreUsuario.Trim();

        return await contexto.Usuarios
            .AsNoTracking()
            .AnyAsync(
                usuario => usuario.NombreUsuario == nombreNormalizado
                    && (identificadorExcluido == null || usuario.Id != identificadorExcluido),
                cancelacion);
    }

    public async Task AgregarAsync(Usuario usuario, CancellationToken cancelacion = default) =>
        await contexto.Usuarios.AddAsync(usuario, cancelacion);

    public void Actualizar(Usuario usuario) => contexto.Usuarios.Update(usuario);

    public void Eliminar(Usuario usuario) => contexto.Usuarios.Remove(usuario);
}
