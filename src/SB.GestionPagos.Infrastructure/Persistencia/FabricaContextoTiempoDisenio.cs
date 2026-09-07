using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SB.GestionPagos.Infrastructure.Persistencia;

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
