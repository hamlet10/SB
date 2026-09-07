using SB.GestionPagos.Application.Dtos.Empleados;
using SB.GestionPagos.Domain.Entidades;

namespace SB.GestionPagos.Application.Contratos.Repositorios;

/// <summary>Puerto de persistencia de empleados (patron Repository).</summary>
public interface IRepositorioEmpleados
{
    Task<Empleado?> ObtenerPorIdAsync(int identificador, CancellationToken cancelacion = default);

    /// <summary>Listado filtrado y paginado. El filtrado se traduce a SQL, no se materializa en memoria.</summary>
    Task<(IReadOnlyList<Empleado> Elementos, int TotalRegistros)> ListarAsync(
        FiltroEmpleadosDto filtro,
        CancellationToken cancelacion = default);

    /// <summary>Listado completo sin paginar, usado por la generacion del reporte semanal.</summary>
    Task<IReadOnlyList<Empleado>> ListarParaReporteAsync(
        string? departamento,
        Domain.Enumeraciones.EstadoEmpleado? estado,
        string? claveTipo,
        CancellationToken cancelacion = default);

    Task<bool> ExisteNumeroSeguroSocialAsync(
        string numeroSeguroSocial,
        int? identificadorExcluido,
        CancellationToken cancelacion = default);

    Task<IReadOnlyList<string>> ListarDepartamentosAsync(CancellationToken cancelacion = default);

    Task AgregarAsync(Empleado empleado, CancellationToken cancelacion = default);

    void Actualizar(Empleado empleado);

    void Eliminar(Empleado empleado);
}
