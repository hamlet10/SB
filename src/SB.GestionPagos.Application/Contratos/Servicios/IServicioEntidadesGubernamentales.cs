using SB.GestionPagos.Application.Dtos.Comun;
using SB.GestionPagos.Application.Dtos.EntidadesGubernamentales;

namespace SB.GestionPagos.Application.Contratos.Servicios;

/// <summary>Mantenimiento de entidades gubernamentales sobre archivo plano (RF-07).</summary>
public interface IServicioEntidadesGubernamentales
{
    Task<ResultadoPaginado<EntidadGubernamentalDto>> ListarAsync(
        FiltroEntidadesGubernamentalesDto filtro,
        CancellationToken cancelacion = default);

    Task<EntidadGubernamentalDto> ObtenerPorIdAsync(int identificador, CancellationToken cancelacion = default);

    Task<EntidadGubernamentalDto> CrearAsync(SolicitudEntidadGubernamentalDto solicitud, CancellationToken cancelacion = default);

    Task<EntidadGubernamentalDto> ActualizarAsync(
        int identificador,
        SolicitudEntidadGubernamentalDto solicitud,
        CancellationToken cancelacion = default);

    Task EliminarAsync(int identificador, CancellationToken cancelacion = default);

    Task<IReadOnlyList<string>> ListarCategoriasAsync(CancellationToken cancelacion = default);

    Task<IReadOnlyList<string>> ListarPoderesDelEstadoAsync(CancellationToken cancelacion = default);

    Task<IReadOnlyList<string>> ListarSectoresAsync(CancellationToken cancelacion = default);
}
