using System.Reflection;
using Microsoft.EntityFrameworkCore;
using SB.GestionPagos.Domain.Comun;
using SB.GestionPagos.Domain.Entidades;

namespace SB.GestionPagos.Infrastructure.Persistencia;

/// <summary>
/// Contexto de Entity Framework Core para los datos relacionales del sistema
/// (empleados y usuarios).
/// <para>
/// La jerarquia de empleados se persiste con la estrategia "una tabla por jerarquia":
/// los tipos derivados y sus valores de discriminador se descubren por reflexion sobre
/// el ensamblado de Dominio, de modo que incorporar un tipo nuevo de empleado no obliga
/// a modificar esta clase (RNF-02).
/// </para>
/// </summary>
public class ContextoBaseDatos : DbContext
{
    public const string NOMBRE_COLUMNA_DISCRIMINADOR = "TipoEmpleado";
    private const string NOMBRE_CONSTANTE_CLAVE_TIPO = "CLAVE_TIPO";
    private const int PRECISION_DECIMAL_TOTAL = 18;
    private const int PRECISION_DECIMAL_ESCALA = 4;

    public ContextoBaseDatos(DbContextOptions<ContextoBaseDatos> opciones) : base(opciones)
    {
    }

    public DbSet<Empleado> Empleados => Set<Empleado>();

    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder constructorModelo)
    {
        base.OnModelCreating(constructorModelo);

        constructorModelo.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        ConfigurarJerarquiaEmpleados(constructorModelo);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder constructorConfiguracion)
    {
        base.ConfigureConventions(constructorConfiguracion);

        // Precision uniforme para todo valor monetario o de tarifa, evitando
        // advertencias del proveedor relacional y perdidas de precision.
        constructorConfiguracion.Properties<decimal>()
            .HavePrecision(PRECISION_DECIMAL_TOTAL, PRECISION_DECIMAL_ESCALA);
    }

    /// <summary>
    /// Registra cada subclase concreta de <see cref="Empleado"/> y su valor de
    /// discriminador, leido de la constante publica CLAVE_TIPO de la propia clase.
    /// </summary>
    private static void ConfigurarJerarquiaEmpleados(ModelBuilder constructorModelo)
    {
        var discriminador = constructorModelo.Entity<Empleado>()
            .HasDiscriminator<string>(NOMBRE_COLUMNA_DISCRIMINADOR);

        IEnumerable<Type> tiposDerivados = typeof(Empleado).Assembly
            .GetTypes()
            .Where(tipo => tipo.IsClass && !tipo.IsAbstract && typeof(Empleado).IsAssignableFrom(tipo))
            .OrderBy(tipo => tipo.Name, StringComparer.Ordinal);

        foreach (Type tipoDerivado in tiposDerivados)
        {
            discriminador.HasValue(tipoDerivado, ObtenerClaveTipo(tipoDerivado));
            CompartirColumnasEntreTiposHermanos(constructorModelo, tipoDerivado);
        }

        constructorModelo.Entity<Empleado>()
            .Property(NOMBRE_COLUMNA_DISCRIMINADOR)
            .HasMaxLength(ConstantesEmpleado.LONGITUD_MAXIMA_CLAVE_TIPO);
    }

    /// <summary>
    /// Fuerza que cada propiedad declarada en un tipo derivado use una columna con su
    /// propio nombre. Asi dos tipos hermanos que comparten un concepto -por ejemplo
    /// las ventas brutas del empleado por comision y del asalariado por comision-
    /// comparten tambien la misma columna, en lugar de generar columnas duplicadas
    /// con el nombre de la clase como prefijo.
    /// </summary>
    private static void CompartirColumnasEntreTiposHermanos(ModelBuilder constructorModelo, Type tipoDerivado)
    {
        var constructorEntidad = constructorModelo.Entity(tipoDerivado);

        IEnumerable<PropertyInfo> propiedadesDeclaradas = tipoDerivado.GetProperties(
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

        foreach (PropertyInfo propiedad in propiedadesDeclaradas)
        {
            if (!propiedad.CanRead || !propiedad.CanWrite)
            {
                continue;
            }

            constructorEntidad.Property(propiedad.Name).HasColumnName(propiedad.Name);
        }
    }

    private static string ObtenerClaveTipo(Type tipoDerivado)
    {
        FieldInfo? campoClave = tipoDerivado.GetField(
            NOMBRE_CONSTANTE_CLAVE_TIPO,
            BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);

        if (campoClave?.GetRawConstantValue() is string claveTipo && !string.IsNullOrWhiteSpace(claveTipo))
        {
            return claveTipo;
        }

        throw new InvalidOperationException(
            $"El tipo de empleado {tipoDerivado.Name} debe declarar la constante publica {NOMBRE_CONSTANTE_CLAVE_TIPO}.");
    }
}
