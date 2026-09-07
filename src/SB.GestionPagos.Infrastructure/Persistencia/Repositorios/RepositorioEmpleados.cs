using Microsoft.EntityFrameworkCore;
using SB.GestionPagos.Application.Contratos.Repositorios;
using SB.GestionPagos.Application.Dtos.Empleados;
using SB.GestionPagos.Domain.Entidades;
using SB.GestionPagos.Domain.Enumeraciones;

namespace SB.GestionPagos.Infrastructure.Persistencia.Repositorios;

/// <summary>
/// Implementacion del repositorio de empleados sobre Entity Framework Core.
/// Todos los filtros se componen sobre <see cref="IQueryable{T}"/> y se traducen a SQL:
/// la base de datos hace el filtrado, el conteo y la paginacion (RNF-04).
/// </summary>
public class RepositorioEmpleados : IRepositorioEmpleados
{
    private readonly ContextoBaseDatos contexto;

    public RepositorioEmpleados(ContextoBaseDatos contexto)
    {
        this.contexto = contexto;
    }

    public async Task<Empleado?> ObtenerPorIdAsync(int identificador, CancellationToken cancelacion = default) =>
        await contexto.Empleados.FirstOrDefaultAsync(empleado => empleado.Id == identificador, cancelacion);

    public async Task<(IReadOnlyList<Empleado> Elementos, int TotalRegistros)> ListarAsync(
        FiltroEmpleadosDto filtro,
        CancellationToken cancelacion = default)
    {
        IQueryable<Empleado> consulta = ConstruirConsultaFiltrada(
            contexto.Empleados.AsNoTracking(),
            filtro.Nombre,
            filtro.Departamento,
            filtro.Estado,
            filtro.ClaveTipo);

        int totalRegistros = await consulta.CountAsync(cancelacion);

        List<Empleado> elementos = await consulta
            .OrderBy(empleado => empleado.ApellidoPaterno)
            .ThenBy(empleado => empleado.PrimerNombre)
            .Skip((filtro.NumeroPagina - 1) * filtro.TamanoPagina)
            .Take(filtro.TamanoPagina)
            .ToListAsync(cancelacion);

        return (elementos, totalRegistros);
    }

    public async Task<IReadOnlyList<Empleado>> ListarParaReporteAsync(
        string? departamento,
        EstadoEmpleado? estado,
        string? claveTipo,
        CancellationToken cancelacion = default)
    {
        IQueryable<Empleado> consulta = ConstruirConsultaFiltrada(
            contexto.Empleados.AsNoTracking(),
            nombre: null,
            departamento,
            estado,
            claveTipo);

        return await consulta
            .OrderBy(empleado => empleado.Departamento)
            .ThenBy(empleado => empleado.ApellidoPaterno)
            .ThenBy(empleado => empleado.PrimerNombre)
            .ToListAsync(cancelacion);
    }

    public async Task<bool> ExisteNumeroSeguroSocialAsync(
        string numeroSeguroSocial,
        int? identificadorExcluido,
        CancellationToken cancelacion = default)
    {
        string numeroNormalizado = numeroSeguroSocial.Trim();

        return await contexto.Empleados
            .AsNoTracking()
            .AnyAsync(
                empleado => empleado.NumeroSeguroSocial == numeroNormalizado
                    && (identificadorExcluido == null || empleado.Id != identificadorExcluido),
                cancelacion);
    }

    public async Task<IReadOnlyList<string>> ListarDepartamentosAsync(CancellationToken cancelacion = default) =>
        await contexto.Empleados
            .AsNoTracking()
            .Select(empleado => empleado.Departamento)
            .Distinct()
            .OrderBy(departamento => departamento)
            .ToListAsync(cancelacion);

    public async Task AgregarAsync(Empleado empleado, CancellationToken cancelacion = default) =>
        await contexto.Empleados.AddAsync(empleado, cancelacion);

    public void Actualizar(Empleado empleado) => contexto.Empleados.Update(empleado);

    public void Eliminar(Empleado empleado) => contexto.Empleados.Remove(empleado);

    /// <summary>
    /// Aplica los criterios de busqueda de forma incremental. Cada condicion se agrega
    /// solo si el filtro trae valor, evitando comparaciones innecesarias en SQL.
    /// </summary>
    private static IQueryable<Empleado> ConstruirConsultaFiltrada(
        IQueryable<Empleado> consulta,
        string? nombre,
        string? departamento,
        EstadoEmpleado? estado,
        string? claveTipo)
    {
        if (!string.IsNullOrWhiteSpace(nombre))
        {
            string nombreBuscado = nombre.Trim();
            consulta = consulta.Where(empleado =>
                EF.Functions.Like(empleado.PrimerNombre, $"%{nombreBuscado}%")
                || EF.Functions.Like(empleado.ApellidoPaterno, $"%{nombreBuscado}%"));
        }

        if (!string.IsNullOrWhiteSpace(departamento))
        {
            string departamentoBuscado = departamento.Trim();
            consulta = consulta.Where(empleado => empleado.Departamento == departamentoBuscado);
        }

        if (estado.HasValue)
        {
            consulta = consulta.Where(empleado => empleado.Estado == estado.Value);
        }

        if (!string.IsNullOrWhiteSpace(claveTipo))
        {
            string claveBuscada = claveTipo.Trim();
            consulta = consulta.Where(empleado =>
                EF.Property<string>(empleado, ContextoBaseDatos.NOMBRE_COLUMNA_DISCRIMINADOR) == claveBuscada);
        }

        return consulta;
    }
}
