using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SB.GestionPagos.Application.Contratos.Repositorios;
using SB.GestionPagos.Domain.Entidades;

namespace SB.GestionPagos.Infrastructure.ArchivoPlano;

/// <summary>
/// Almacen del mantenimiento de entidades gubernamentales sobre un archivo de texto
/// plano ubicado dentro del proyecto, tal como exigen las especificaciones tecnicas
/// de la API (RF-07).
/// <para>
/// El contenido se mantiene en memoria y se vuelca al archivo en cada escritura.
/// El acceso se serializa con un semaforo para soportar peticiones concurrentes, y la
/// escritura se hace sobre un archivo temporal que luego se reemplaza, de modo que una
/// interrupcion no deje el archivo a medio escribir.
/// </para>
/// </summary>
public class RepositorioEntidadesGubernamentalesArchivo : IRepositorioEntidadesGubernamentales, IDisposable
{
    private const string EXTENSION_TEMPORAL = ".tmp";
    private const int IDENTIFICADOR_INICIAL = 1;

    private static readonly JsonSerializerOptions OPCIONES_SERIALIZACION = new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    private readonly SemaphoreSlim semaforoAcceso = new SemaphoreSlim(initialCount: 1, maxCount: 1);
    private readonly string rutaArchivoCompleta;
    private readonly ILogger<RepositorioEntidadesGubernamentalesArchivo> registrador;

    private List<EntidadGubernamental>? entidadesEnMemoria;

    public RepositorioEntidadesGubernamentalesArchivo(
        IOptions<OpcionesArchivoEntidades> opciones,
        ILogger<RepositorioEntidadesGubernamentalesArchivo> registrador)
    {
        this.registrador = registrador;

        string rutaConfigurada = opciones.Value.RutaArchivo;
        rutaArchivoCompleta = Path.IsPathRooted(rutaConfigurada)
            ? rutaConfigurada
            : Path.Combine(AppContext.BaseDirectory, rutaConfigurada);
    }

    public async Task<IReadOnlyList<EntidadGubernamental>> ListarTodasAsync(CancellationToken cancelacion = default)
    {
        await semaforoAcceso.WaitAsync(cancelacion);

        try
        {
            List<EntidadGubernamental> entidades = await CargarEntidadesAsync(cancelacion);
            return entidades.Select(ClonarEntidad).ToList();
        }
        finally
        {
            semaforoAcceso.Release();
        }
    }

    public async Task<EntidadGubernamental?> ObtenerPorIdAsync(int identificador, CancellationToken cancelacion = default)
    {
        await semaforoAcceso.WaitAsync(cancelacion);

        try
        {
            List<EntidadGubernamental> entidades = await CargarEntidadesAsync(cancelacion);
            EntidadGubernamental? entidad = entidades.FirstOrDefault(elemento => elemento.Id == identificador);
            return entidad is null ? null : ClonarEntidad(entidad);
        }
        finally
        {
            semaforoAcceso.Release();
        }
    }

    public async Task<EntidadGubernamental> AgregarAsync(
        EntidadGubernamental entidad,
        CancellationToken cancelacion = default)
    {
        await semaforoAcceso.WaitAsync(cancelacion);

        try
        {
            List<EntidadGubernamental> entidades = await CargarEntidadesAsync(cancelacion);

            entidad.Id = entidades.Count == 0
                ? IDENTIFICADOR_INICIAL
                : entidades.Max(elemento => elemento.Id) + 1;

            entidades.Add(entidad);
            await GuardarEntidadesAsync(entidades, cancelacion);

            return ClonarEntidad(entidad);
        }
        finally
        {
            semaforoAcceso.Release();
        }
    }

    public async Task ActualizarAsync(EntidadGubernamental entidad, CancellationToken cancelacion = default)
    {
        await semaforoAcceso.WaitAsync(cancelacion);

        try
        {
            List<EntidadGubernamental> entidades = await CargarEntidadesAsync(cancelacion);
            int posicion = entidades.FindIndex(elemento => elemento.Id == entidad.Id);

            if (posicion < 0)
            {
                return;
            }

            entidades[posicion] = ClonarEntidad(entidad);
            await GuardarEntidadesAsync(entidades, cancelacion);
        }
        finally
        {
            semaforoAcceso.Release();
        }
    }

    public async Task EliminarAsync(int identificador, CancellationToken cancelacion = default)
    {
        await semaforoAcceso.WaitAsync(cancelacion);

        try
        {
            List<EntidadGubernamental> entidades = await CargarEntidadesAsync(cancelacion);
            int eliminados = entidades.RemoveAll(elemento => elemento.Id == identificador);

            if (eliminados > 0)
            {
                await GuardarEntidadesAsync(entidades, cancelacion);
            }
        }
        finally
        {
            semaforoAcceso.Release();
        }
    }

    public async Task<bool> ExisteNombreAsync(
        string nombre,
        int? identificadorExcluido,
        CancellationToken cancelacion = default)
    {
        await semaforoAcceso.WaitAsync(cancelacion);

        try
        {
            List<EntidadGubernamental> entidades = await CargarEntidadesAsync(cancelacion);

            return entidades.Any(elemento =>
                string.Equals(elemento.Nombre, nombre, StringComparison.OrdinalIgnoreCase)
                && (!identificadorExcluido.HasValue || elemento.Id != identificadorExcluido.Value));
        }
        finally
        {
            semaforoAcceso.Release();
        }
    }

    public void Dispose()
    {
        semaforoAcceso.Dispose();
        GC.SuppressFinalize(this);
    }

    private async Task<List<EntidadGubernamental>> CargarEntidadesAsync(CancellationToken cancelacion)
    {
        if (entidadesEnMemoria is not null)
        {
            return entidadesEnMemoria;
        }

        if (!File.Exists(rutaArchivoCompleta))
        {
            registrador.LogWarning(
                "No se encontro el archivo de entidades gubernamentales en {Ruta}. Se inicia un catalogo vacio.",
                rutaArchivoCompleta);
            entidadesEnMemoria = new List<EntidadGubernamental>();
            return entidadesEnMemoria;
        }

        await using FileStream flujo = File.OpenRead(rutaArchivoCompleta);

        entidadesEnMemoria = await JsonSerializer.DeserializeAsync<List<EntidadGubernamental>>(
            flujo,
            OPCIONES_SERIALIZACION,
            cancelacion) ?? new List<EntidadGubernamental>();

        registrador.LogInformation(
            "Catalogo de entidades gubernamentales cargado desde {Ruta}. Registros={Cantidad}",
            rutaArchivoCompleta,
            entidadesEnMemoria.Count);

        return entidadesEnMemoria;
    }

    private async Task GuardarEntidadesAsync(List<EntidadGubernamental> entidades, CancellationToken cancelacion)
    {
        string? directorio = Path.GetDirectoryName(rutaArchivoCompleta);

        if (!string.IsNullOrWhiteSpace(directorio))
        {
            Directory.CreateDirectory(directorio);
        }

        string rutaTemporal = rutaArchivoCompleta + EXTENSION_TEMPORAL;

        await using (FileStream flujo = File.Create(rutaTemporal))
        {
            await JsonSerializer.SerializeAsync(flujo, entidades, OPCIONES_SERIALIZACION, cancelacion);
        }

        File.Copy(rutaTemporal, rutaArchivoCompleta, overwrite: true);
        File.Delete(rutaTemporal);

        entidadesEnMemoria = entidades;

        registrador.LogInformation(
            "Archivo de entidades gubernamentales actualizado. Registros={Cantidad}",
            entidades.Count);
    }

    private static EntidadGubernamental ClonarEntidad(EntidadGubernamental entidad) => new EntidadGubernamental
    {
        Id = entidad.Id,
        Nombre = entidad.Nombre,
        Categoria = entidad.Categoria,
        PoderDelEstado = entidad.PoderDelEstado,
        Sector = entidad.Sector
    };
}
