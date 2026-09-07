using SB.GestionPagos.Application.Dtos.Empleados;
using SB.GestionPagos.Domain.Entidades;

namespace SB.GestionPagos.Application.Contratos.Repositorios;

public interface IRepositorioEmpleados
{
    Task<Empleado?> ObtenerPorIdAsync(int identificador, CancellationToken cancelacion = default);

    Task<(IReadOnlyList<Empleado> Elementos, int TotalRegistros)> ListarAsync(
        FiltroEmpleadosDto filtro,
        CancellationToken cancelacion = default);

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
