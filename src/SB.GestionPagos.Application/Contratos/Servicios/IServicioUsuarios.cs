using SB.GestionPagos.Application.Dtos.Autenticacion;

namespace SB.GestionPagos.Application.Contratos.Servicios;

/// <summary>Gestion de usuarios y roles (RF-05).</summary>
public interface IServicioUsuarios
{
    Task<IReadOnlyList<UsuarioDto>> ListarAsync(CancellationToken cancelacion = default);

    Task<UsuarioDto> ObtenerPorIdAsync(int identificador, CancellationToken cancelacion = default);

    Task<UsuarioDto> CrearAsync(SolicitudUsuarioDto solicitud, CancellationToken cancelacion = default);

    Task<UsuarioDto> ActualizarAsync(int identificador, SolicitudUsuarioDto solicitud, CancellationToken cancelacion = default);

    Task EliminarAsync(int identificador, CancellationToken cancelacion = default);
}
