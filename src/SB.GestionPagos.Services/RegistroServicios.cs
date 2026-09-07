using Microsoft.Extensions.DependencyInjection;
using SB.GestionPagos.Application.Contratos.Servicios;
using SB.GestionPagos.Application.Contratos.TiposEmpleado;
using SB.GestionPagos.Services.Autenticacion;
using SB.GestionPagos.Services.Empleados;
using SB.GestionPagos.Services.EntidadesGubernamentales;
using SB.GestionPagos.Services.Reportes;
using SB.GestionPagos.Services.TiposEmpleado;
using SB.GestionPagos.Services.Usuarios;

namespace SB.GestionPagos.Services;

/// <summary>
/// Registro de la capa de Servicios en el contenedor de inyeccion de dependencias.
/// <para>
/// Para incorporar un quinto tipo de empleado basta con crear su clase de dominio,
/// su definicion y agregar una unica linea en <c>RegistrarTiposEmpleado</c>. Ninguna
/// clase existente se modifica (RNF-02).
/// </para>
/// </summary>
public static class RegistroServicios
{
    public static IServiceCollection AgregarCapaServicios(this IServiceCollection servicios)
    {
        RegistrarTiposEmpleado(servicios);

        servicios.AddSingleton<IRegistroTiposEmpleado, RegistroTiposEmpleado>();
        servicios.AddSingleton<IServicioTiposEmpleado, ServicioTiposEmpleado>();

        servicios.AddScoped<IServicioEmpleados, ServicioEmpleados>();
        servicios.AddScoped<IServicioAutenticacion, ServicioAutenticacion>();
        servicios.AddScoped<IServicioUsuarios, ServicioUsuarios>();
        servicios.AddScoped<IServicioReportes, ServicioReportes>();
        servicios.AddScoped<IServicioEntidadesGubernamentales, ServicioEntidadesGubernamentales>();

        return servicios;
    }

    /// <summary>
    /// Punto unico de extension del catalogo de tipos de empleado.
    /// Cada definicion se resuelve despues por el registro sin acoplamiento adicional.
    /// </summary>
    private static void RegistrarTiposEmpleado(IServiceCollection servicios)
    {
        servicios.AddSingleton<IDefinicionTipoEmpleado, DefinicionEmpleadoAsalariado>();
        servicios.AddSingleton<IDefinicionTipoEmpleado, DefinicionEmpleadoPorHoras>();
        servicios.AddSingleton<IDefinicionTipoEmpleado, DefinicionEmpleadoPorComision>();
        servicios.AddSingleton<IDefinicionTipoEmpleado, DefinicionEmpleadoAsalariadoPorComision>();
    }
}
