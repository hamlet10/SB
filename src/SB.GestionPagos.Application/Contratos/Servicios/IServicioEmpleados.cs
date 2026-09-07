using SB.GestionPagos.Application.Dtos.Comun;
using SB.GestionPagos.Application.Dtos.Empleados;

namespace SB.GestionPagos.Application.Contratos.Servicios;

/// <summary>Casos de uso del mantenimiento de empleados (RF-01).</summary>
public interface IServicioEmpleados
{
    Task<ResultadoPaginado<EmpleadoDto>> ListarAsync(FiltroEmpleadosDto filtro, CancellationToken cancelacion = default);

    Task<EmpleadoDto> ObtenerPorIdAsync(int identificador, CancellationToken cancelacion = default);

    Task<EmpleadoDto> CrearAsync(SolicitudEmpleadoDto solicitud, CancellationToken cancelacion = default);

    Task<EmpleadoDto> ActualizarAsync(int identificador, SolicitudEmpleadoDto solicitud, CancellationToken cancelacion = default);

    Task EliminarAsync(int identificador, CancellationToken cancelacion = default);

    Task<IReadOnlyList<string>> ListarDepartamentosAsync(CancellationToken cancelacion = default);
}
