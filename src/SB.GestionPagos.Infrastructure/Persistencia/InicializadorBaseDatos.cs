using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SB.GestionPagos.Application.Contratos.Seguridad;
using SB.GestionPagos.Domain.Entidades;
using SB.GestionPagos.Domain.Enumeraciones;

namespace SB.GestionPagos.Infrastructure.Persistencia;

/// <summary>
/// Prepara la base de datos al arrancar la aplicacion: aplica el esquema y siembra
/// datos de ejemplo si aun no existen. La siembra es idempotente, de modo que la
/// aplicacion puede reiniciarse sin duplicar registros (RNF-05).
/// </summary>
public class InicializadorBaseDatos
{
    public const string NOMBRE_USUARIO_ADMINISTRADOR = "administrador";
    public const string NOMBRE_USUARIO_CONSULTA = "usuario";
    public const string CONTRASENA_INICIAL_ADMINISTRADOR = "Admin*2025";
    public const string CONTRASENA_INICIAL_CONSULTA = "Usuario*2025";

    private readonly ContextoBaseDatos contexto;
    private readonly IServicioContrasenas servicioContrasenas;
    private readonly ILogger<InicializadorBaseDatos> registrador;

    public InicializadorBaseDatos(
        ContextoBaseDatos contexto,
        IServicioContrasenas servicioContrasenas,
        ILogger<InicializadorBaseDatos> registrador)
    {
        this.contexto = contexto;
        this.servicioContrasenas = servicioContrasenas;
        this.registrador = registrador;
    }

    public async Task InicializarAsync(CancellationToken cancelacion = default)
    {
        await AplicarEsquemaAsync(cancelacion);
        await SembrarUsuariosAsync(cancelacion);
        await SembrarEmpleadosAsync(cancelacion);
    }

    /// <summary>
    /// Aplica las migraciones cuando el proveedor las soporta. Con el proveedor de
    /// respaldo en archivo local se crea el esquema directamente desde el modelo.
    /// </summary>
    private async Task AplicarEsquemaAsync(CancellationToken cancelacion)
    {
        if (contexto.Database.IsRelational() && contexto.Database.ProviderName?.Contains("SqlServer", StringComparison.OrdinalIgnoreCase) == true)
        {
            await contexto.Database.MigrateAsync(cancelacion);
            registrador.LogInformation("Migraciones aplicadas sobre SQL Server.");
            return;
        }

        await contexto.Database.EnsureCreatedAsync(cancelacion);
        registrador.LogInformation("Esquema creado a partir del modelo para el proveedor {Proveedor}.", contexto.Database.ProviderName);
    }

    private async Task SembrarUsuariosAsync(CancellationToken cancelacion)
    {
        if (await contexto.Usuarios.AnyAsync(cancelacion))
        {
            return;
        }

        contexto.Usuarios.AddRange(
            ConstruirUsuario(
                NOMBRE_USUARIO_ADMINISTRADOR,
                "Administrador del Sistema",
                "administrador@sb.gob.do",
                CONTRASENA_INICIAL_ADMINISTRADOR,
                RolUsuario.Administrador),
            ConstruirUsuario(
                NOMBRE_USUARIO_CONSULTA,
                "Usuario de Consulta",
                "usuario@sb.gob.do",
                CONTRASENA_INICIAL_CONSULTA,
                RolUsuario.Usuario));

        await contexto.SaveChangesAsync(cancelacion);
        registrador.LogInformation("Usuarios iniciales sembrados.");
    }

    private async Task SembrarEmpleadosAsync(CancellationToken cancelacion)
    {
        if (await contexto.Empleados.AnyAsync(cancelacion))
        {
            return;
        }

        var empleados = new List<Empleado>
        {
            new EmpleadoAsalariado
            {
                PrimerNombre = "Carlos",
                ApellidoPaterno = "Guzman",
                NumeroSeguroSocial = "001-0000001",
                Departamento = "Tecnologia",
                Estado = EstadoEmpleado.Activo,
                SalarioSemanal = 35000m
            },
            new EmpleadoAsalariado
            {
                PrimerNombre = "Rosa",
                ApellidoPaterno = "Peralta",
                NumeroSeguroSocial = "001-0000002",
                Departamento = "Recursos Humanos",
                Estado = EstadoEmpleado.Activo,
                SalarioSemanal = 28000m
            },
            new EmpleadoPorHoras
            {
                PrimerNombre = "Luis",
                ApellidoPaterno = "Mercedes",
                NumeroSeguroSocial = "001-0000003",
                Departamento = "Operaciones",
                Estado = EstadoEmpleado.Activo,
                SueldoPorHora = 450m,
                HorasTrabajadas = 38m
            },
            new EmpleadoPorHoras
            {
                PrimerNombre = "Ana",
                ApellidoPaterno = "Reyes",
                NumeroSeguroSocial = "001-0000004",
                Departamento = "Operaciones",
                Estado = EstadoEmpleado.Activo,
                SueldoPorHora = 500m,
                HorasTrabajadas = 46m
            },
            new EmpleadoPorComision
            {
                PrimerNombre = "Jose",
                ApellidoPaterno = "Fernandez",
                NumeroSeguroSocial = "001-0000005",
                Departamento = "Ventas",
                Estado = EstadoEmpleado.Activo,
                VentasBrutas = 480000m,
                TarifaComision = 0.055m
            },
            new EmpleadoAsalariadoPorComision
            {
                PrimerNombre = "Maria",
                ApellidoPaterno = "Santana",
                NumeroSeguroSocial = "001-0000006",
                Departamento = "Ventas",
                Estado = EstadoEmpleado.Activo,
                VentasBrutas = 610000m,
                TarifaComision = 0.04m,
                SalarioBase = 22000m
            },
            new EmpleadoAsalariado
            {
                PrimerNombre = "Pedro",
                ApellidoPaterno = "Encarnacion",
                NumeroSeguroSocial = "001-0000007",
                Departamento = "Finanzas",
                Estado = EstadoEmpleado.Inactivo,
                SalarioSemanal = 31000m
            }
        };

        contexto.Empleados.AddRange(empleados);
        await contexto.SaveChangesAsync(cancelacion);

        registrador.LogInformation("Empleados de ejemplo sembrados. Cantidad={Cantidad}", empleados.Count);
    }

    private Usuario ConstruirUsuario(
        string nombreUsuario,
        string nombreCompleto,
        string correoElectronico,
        string contrasena,
        RolUsuario rol)
    {
        (string hash, string sal) = servicioContrasenas.GenerarHash(contrasena);

        return new Usuario
        {
            NombreUsuario = nombreUsuario,
            NombreCompleto = nombreCompleto,
            CorreoElectronico = correoElectronico,
            HashContrasena = hash,
            SalContrasena = sal,
            Rol = rol,
            EstaActivo = true,
            FechaCreacion = DateTime.UtcNow
        };
    }
}
