using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SB.GestionPagos.Application.Contratos.Repositorios;
using SB.GestionPagos.Application.Contratos.Seguridad;
using SB.GestionPagos.Infrastructure.ArchivoPlano;
using SB.GestionPagos.Infrastructure.Comun;
using SB.GestionPagos.Infrastructure.Persistencia;
using SB.GestionPagos.Infrastructure.Persistencia.Repositorios;
using SB.GestionPagos.Infrastructure.Seguridad;

namespace SB.GestionPagos.Infrastructure;

/// <summary>Registro de la capa de Infraestructura en el contenedor de dependencias.</summary>
public static class RegistroInfraestructura
{
    public const string NOMBRE_CADENA_CONEXION = "ConexionPrincipal";
    public const string CLAVE_PROVEEDOR_BASE_DATOS = "ProveedorBaseDatos";
    public const string PROVEEDOR_SQL_SERVER = "SqlServer";
    public const string PROVEEDOR_SQLITE = "Sqlite";

    public static IServiceCollection AgregarCapaInfraestructura(
        this IServiceCollection servicios,
        IConfiguration configuracion)
    {
        servicios.Configure<OpcionesJwt>(configuracion.GetSection(OpcionesJwt.NOMBRE_SECCION));
        servicios.Configure<OpcionesArchivoEntidades>(
            configuracion.GetSection(OpcionesArchivoEntidades.NOMBRE_SECCION));

        RegistrarContextoBaseDatos(servicios, configuracion);

        servicios.AddScoped<IRepositorioEmpleados, RepositorioEmpleados>();
        servicios.AddScoped<IRepositorioUsuarios, RepositorioUsuarios>();
        servicios.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>();

        // El mantenimiento de entidades gubernamentales usa un archivo de texto plano
        // compartido: se registra como instancia unica para serializar los accesos.
        servicios.AddSingleton<IRepositorioEntidadesGubernamentales, RepositorioEntidadesGubernamentalesArchivo>();

        servicios.AddSingleton<IProveedorFechaHora, ProveedorFechaHoraSistema>();
        servicios.AddSingleton<IServicioContrasenas, ServicioContrasenas>();
        servicios.AddScoped<IGeneradorTokens, GeneradorTokensJwt>();

        servicios.AddScoped<InicializadorBaseDatos>();

        return servicios;
    }

    /// <summary>
    /// Selecciona el proveedor relacional configurado. SQL Server es el proveedor
    /// objetivo de la prueba; el proveedor de archivo local existe para que la
    /// solucion pueda ejecutarse y evaluarse sin instalar un motor de base de datos.
    /// </summary>
    private static void RegistrarContextoBaseDatos(IServiceCollection servicios, IConfiguration configuracion)
    {
        string proveedor = configuracion.GetValue<string>(CLAVE_PROVEEDOR_BASE_DATOS) ?? PROVEEDOR_SQL_SERVER;
        string cadenaConexion = configuracion.GetConnectionString(NOMBRE_CADENA_CONEXION)
            ?? throw new InvalidOperationException(
                $"No se encontro la cadena de conexion '{NOMBRE_CADENA_CONEXION}' en AppSettings.json.");

        servicios.AddDbContext<ContextoBaseDatos>(opciones =>
        {
            if (string.Equals(proveedor, PROVEEDOR_SQLITE, StringComparison.OrdinalIgnoreCase))
            {
                AsegurarDirectorioDelArchivo(cadenaConexion);
                opciones.UseSqlite(cadenaConexion);
                return;
            }

            opciones.UseSqlServer(cadenaConexion, opcionesSqlServer =>
                opcionesSqlServer.MigrationsAssembly(typeof(ContextoBaseDatos).Assembly.FullName));
        });
    }

    /// <summary>
    /// El proveedor de archivo local no crea la carpeta contenedora del archivo de
    /// datos, por lo que se garantiza su existencia antes del primer acceso.
    /// </summary>
    private static void AsegurarDirectorioDelArchivo(string cadenaConexion)
    {
        var constructorCadena = new SqliteConnectionStringBuilder(cadenaConexion);
        string rutaArchivo = constructorCadena.DataSource;

        if (string.IsNullOrWhiteSpace(rutaArchivo))
        {
            return;
        }

        string rutaCompleta = Path.IsPathRooted(rutaArchivo)
            ? rutaArchivo
            : Path.Combine(Directory.GetCurrentDirectory(), rutaArchivo);

        string? directorio = Path.GetDirectoryName(rutaCompleta);

        if (!string.IsNullOrWhiteSpace(directorio))
        {
            Directory.CreateDirectory(directorio);
        }
    }
}
