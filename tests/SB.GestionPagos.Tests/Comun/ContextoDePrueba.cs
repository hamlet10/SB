using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using SB.GestionPagos.Application.Contratos.Seguridad;
using SB.GestionPagos.Application.Contratos.TiposEmpleado;
using SB.GestionPagos.Infrastructure.Persistencia;
using SB.GestionPagos.Services.TiposEmpleado;

namespace SB.GestionPagos.Tests.Comun;

public sealed class ContextoDePrueba : IDisposable
{
    private const string CADENA_CONEXION_EN_MEMORIA = "Data Source=:memory:";

    private readonly SqliteConnection conexion;

    public ContextoDePrueba()
    {
        conexion = new SqliteConnection(CADENA_CONEXION_EN_MEMORIA);
        conexion.Open();

        var opciones = new DbContextOptionsBuilder<ContextoBaseDatos>()
            .UseSqlite(conexion)
            .Options;

        Contexto = new ContextoBaseDatos(opciones);
        Contexto.Database.EnsureCreated();

        RegistroTiposEmpleado = new RegistroTiposEmpleado(new IDefinicionTipoEmpleado[]
        {
            new DefinicionEmpleadoAsalariado(),
            new DefinicionEmpleadoPorHoras(),
            new DefinicionEmpleadoPorComision(),
            new DefinicionEmpleadoAsalariadoPorComision()
        });
    }

    public ContextoBaseDatos Contexto { get; }

    public IRegistroTiposEmpleado RegistroTiposEmpleado { get; }

    public IProveedorFechaHora ProveedorFechaHora { get; } = new ProveedorFechaHoraFijo();

    public static NullLogger<TCategoria> CrearRegistrador<TCategoria>() => NullLogger<TCategoria>.Instance;

    public void Dispose()
    {
        Contexto.Dispose();
        conexion.Dispose();
    }
}

public class ProveedorFechaHoraFijo : IProveedorFechaHora
{
    public static readonly DateTime FECHA_FIJA = new DateTime(2025, 9, 10, 12, 0, 0, DateTimeKind.Utc);

    public DateTime AhoraUtc => FECHA_FIJA;
}
