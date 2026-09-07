using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SB.GestionPagos.Infrastructure.Persistencia;

/// <summary>
/// Fabrica utilizada por las herramientas de linea de comandos de Entity Framework Core
/// (dotnet ef) para construir el contexto fuera de la aplicacion.
/// <para>
/// Fija SQL Server como proveedor porque las migraciones versionadas del repositorio
/// son las de SQL Server, que es el motor objetivo de la solucion. No abre ninguna
/// conexion: la cadena solo se usa para elegir el generador de SQL.
/// </para>
/// </summary>
public class FabricaContextoTiempoDisenio : IDesignTimeDbContextFactory<ContextoBaseDatos>
{
    private const string CADENA_CONEXION_DISENIO =
        "Server=localhost;Database=SB_GestionPagos;Trusted_Connection=True;TrustServerCertificate=True";

    public ContextoBaseDatos CreateDbContext(string[] argumentos)
    {
        var constructorOpciones = new DbContextOptionsBuilder<ContextoBaseDatos>();

        constructorOpciones.UseSqlServer(
            CADENA_CONEXION_DISENIO,
            opciones => opciones.MigrationsAssembly(typeof(ContextoBaseDatos).Assembly.FullName));

        return new ContextoBaseDatos(constructorOpciones.Options);
    }
}
