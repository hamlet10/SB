using Microsoft.Extensions.Logging;
using SB.GestionPagos.Application.Contratos.Repositorios;
using SB.GestionPagos.Application.Contratos.Servicios;
using SB.GestionPagos.Application.Dtos.Comun;
using SB.GestionPagos.Application.Dtos.EntidadesGubernamentales;
using SB.GestionPagos.Application.Excepciones;
using SB.GestionPagos.Domain.Entidades;
using SB.GestionPagos.Services.Mapeadores;

namespace SB.GestionPagos.Services.EntidadesGubernamentales;

/// <summary>
/// Mantenimiento del listado de entidades gubernamentales de la Republica Dominicana (RF-07).
/// El almacenamiento es un archivo de texto plano dentro del proyecto; el servicio
/// desconoce ese detalle porque depende del puerto correspondiente.
/// </summary>
public class ServicioEntidadesGubernamentales : IServicioEntidadesGubernamentales
{
    private const string NOMBRE_RECURSO = "la entidad gubernamental";

    private readonly IRepositorioEntidadesGubernamentales repositorioEntidades;
    private readonly ILogger<ServicioEntidadesGubernamentales> registrador;

    public ServicioEntidadesGubernamentales(
        IRepositorioEntidadesGubernamentales repositorioEntidades,
        ILogger<ServicioEntidadesGubernamentales> registrador)
    {
        this.repositorioEntidades = repositorioEntidades;
        this.registrador = registrador;
    }

    public async Task<ResultadoPaginado<EntidadGubernamentalDto>> ListarAsync(
        FiltroEntidadesGubernamentalesDto filtro,
        CancellationToken cancelacion = default)
    {
        IReadOnlyList<EntidadGubernamental> entidades = await repositorioEntidades.ListarTodasAsync(cancelacion);

        IEnumerable<EntidadGubernamental> consulta = entidades;

        if (!string.IsNullOrWhiteSpace(filtro.Nombre))
        {
            consulta = consulta.Where(entidad =>
                entidad.Nombre.Contains(filtro.Nombre.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(filtro.Categoria))
        {
            consulta = consulta.Where(entidad =>
                string.Equals(entidad.Categoria, filtro.Categoria.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(filtro.PoderDelEstado))
        {
            consulta = consulta.Where(entidad =>
                string.Equals(entidad.PoderDelEstado, filtro.PoderDelEstado.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(filtro.Sector))
        {
            consulta = consulta.Where(entidad =>
                string.Equals(entidad.Sector, filtro.Sector.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        List<EntidadGubernamental> resultado = consulta
            .OrderBy(entidad => entidad.Nombre, StringComparer.OrdinalIgnoreCase)
            .ToList();

        List<EntidadGubernamentalDto> pagina = resultado
            .Skip((filtro.NumeroPagina - 1) * filtro.TamanoPagina)
            .Take(filtro.TamanoPagina)
            .Select(MapeadorEntidadesGubernamentales.ConvertirADto)
            .ToList();

        registrador.LogInformation(
            "Consulta de entidades gubernamentales. Resultados={Total} Pagina={Pagina}",
            resultado.Count,
            filtro.NumeroPagina);

        return new ResultadoPaginado<EntidadGubernamentalDto>(
            pagina,
            resultado.Count,
            filtro.NumeroPagina,
            filtro.TamanoPagina);
    }

    public async Task<EntidadGubernamentalDto> ObtenerPorIdAsync(int identificador, CancellationToken cancelacion = default)
    {
        EntidadGubernamental entidad = await ObtenerEntidadOFallarAsync(identificador, cancelacion);
        return MapeadorEntidadesGubernamentales.ConvertirADto(entidad);
    }

    public async Task<EntidadGubernamentalDto> CrearAsync(
        SolicitudEntidadGubernamentalDto solicitud,
        CancellationToken cancelacion = default)
    {
        await ValidarNombreUnicoAsync(solicitud.Nombre, null, cancelacion);

        var entidad = new EntidadGubernamental
        {
            Nombre = solicitud.Nombre.Trim(),
            Categoria = solicitud.Categoria.Trim(),
            PoderDelEstado = solicitud.PoderDelEstado.Trim(),
            Sector = solicitud.Sector.Trim()
        };

        EntidadGubernamental entidadCreada = await repositorioEntidades.AgregarAsync(entidad, cancelacion);

        registrador.LogInformation(
            "Entidad gubernamental creada. Identificador={Identificador} Nombre={Nombre}",
            entidadCreada.Id,
            entidadCreada.Nombre);

        return MapeadorEntidadesGubernamentales.ConvertirADto(entidadCreada);
    }

    public async Task<EntidadGubernamentalDto> ActualizarAsync(
        int identificador,
        SolicitudEntidadGubernamentalDto solicitud,
        CancellationToken cancelacion = default)
    {
        EntidadGubernamental entidad = await ObtenerEntidadOFallarAsync(identificador, cancelacion);
        await ValidarNombreUnicoAsync(solicitud.Nombre, identificador, cancelacion);

        entidad.Nombre = solicitud.Nombre.Trim();
        entidad.Categoria = solicitud.Categoria.Trim();
        entidad.PoderDelEstado = solicitud.PoderDelEstado.Trim();
        entidad.Sector = solicitud.Sector.Trim();

        await repositorioEntidades.ActualizarAsync(entidad, cancelacion);

        registrador.LogInformation("Entidad gubernamental actualizada. Identificador={Identificador}", identificador);

        return MapeadorEntidadesGubernamentales.ConvertirADto(entidad);
    }

    public async Task EliminarAsync(int identificador, CancellationToken cancelacion = default)
    {
        await ObtenerEntidadOFallarAsync(identificador, cancelacion);
        await repositorioEntidades.EliminarAsync(identificador, cancelacion);

        registrador.LogWarning("Entidad gubernamental eliminada. Identificador={Identificador}", identificador);
    }

    public async Task<IReadOnlyList<string>> ListarCategoriasAsync(CancellationToken cancelacion = default) =>
        await ListarValoresDistintosAsync(entidad => entidad.Categoria, cancelacion);

    public async Task<IReadOnlyList<string>> ListarPoderesDelEstadoAsync(CancellationToken cancelacion = default) =>
        await ListarValoresDistintosAsync(entidad => entidad.PoderDelEstado, cancelacion);

    public async Task<IReadOnlyList<string>> ListarSectoresAsync(CancellationToken cancelacion = default) =>
        await ListarValoresDistintosAsync(entidad => entidad.Sector, cancelacion);

    private async Task<IReadOnlyList<string>> ListarValoresDistintosAsync(
        Func<EntidadGubernamental, string> selector,
        CancellationToken cancelacion)
    {
        IReadOnlyList<EntidadGubernamental> entidades = await repositorioEntidades.ListarTodasAsync(cancelacion);

        return entidades
            .Select(selector)
            .Where(valor => !string.IsNullOrWhiteSpace(valor))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(valor => valor, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private async Task<EntidadGubernamental> ObtenerEntidadOFallarAsync(int identificador, CancellationToken cancelacion)
    {
        EntidadGubernamental? entidad = await repositorioEntidades.ObtenerPorIdAsync(identificador, cancelacion);

        if (entidad is null)
        {
            throw new ExcepcionRecursoNoEncontrado(NOMBRE_RECURSO, identificador);
        }

        return entidad;
    }

    private async Task ValidarNombreUnicoAsync(string nombre, int? identificadorExcluido, CancellationToken cancelacion)
    {
        string nombreNormalizado = nombre.Trim();
        bool existe = await repositorioEntidades.ExisteNombreAsync(nombreNormalizado, identificadorExcluido, cancelacion);

        if (existe)
        {
            throw new ExcepcionConflicto($"Ya existe una entidad gubernamental con el nombre {nombreNormalizado}.");
        }
    }
}
