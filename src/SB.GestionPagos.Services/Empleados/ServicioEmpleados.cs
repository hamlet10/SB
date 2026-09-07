using Microsoft.Extensions.Logging;
using SB.GestionPagos.Application.Contratos.Repositorios;
using SB.GestionPagos.Application.Contratos.Seguridad;
using SB.GestionPagos.Application.Contratos.Servicios;
using SB.GestionPagos.Application.Contratos.TiposEmpleado;
using SB.GestionPagos.Application.Dtos.Comun;
using SB.GestionPagos.Application.Dtos.Empleados;
using SB.GestionPagos.Application.Excepciones;
using SB.GestionPagos.Domain.Entidades;
using SB.GestionPagos.Services.Mapeadores;

namespace SB.GestionPagos.Services.Empleados;

/// <summary>
/// Orquesta los casos de uso del mantenimiento de empleados (RF-01).
/// No conoce Entity Framework ni ningun detalle de almacenamiento: depende
/// exclusivamente de los puertos definidos en la capa de Aplicacion.
/// </summary>
public class ServicioEmpleados : IServicioEmpleados
{
    private const string NOMBRE_RECURSO = "el empleado";

    private readonly IRepositorioEmpleados repositorioEmpleados;
    private readonly IUnidadDeTrabajo unidadDeTrabajo;
    private readonly IRegistroTiposEmpleado registroTiposEmpleado;
    private readonly IProveedorFechaHora proveedorFechaHora;
    private readonly ILogger<ServicioEmpleados> registrador;

    public ServicioEmpleados(
        IRepositorioEmpleados repositorioEmpleados,
        IUnidadDeTrabajo unidadDeTrabajo,
        IRegistroTiposEmpleado registroTiposEmpleado,
        IProveedorFechaHora proveedorFechaHora,
        ILogger<ServicioEmpleados> registrador)
    {
        this.repositorioEmpleados = repositorioEmpleados;
        this.unidadDeTrabajo = unidadDeTrabajo;
        this.registroTiposEmpleado = registroTiposEmpleado;
        this.proveedorFechaHora = proveedorFechaHora;
        this.registrador = registrador;
    }

    public async Task<ResultadoPaginado<EmpleadoDto>> ListarAsync(
        FiltroEmpleadosDto filtro,
        CancellationToken cancelacion = default)
    {
        (IReadOnlyList<Empleado> elementos, int totalRegistros) =
            await repositorioEmpleados.ListarAsync(filtro, cancelacion);

        registrador.LogInformation(
            "Consulta de empleados. Nombre={Nombre} Departamento={Departamento} Estado={Estado} Resultados={Total}",
            filtro.Nombre,
            filtro.Departamento,
            filtro.Estado,
            totalRegistros);

        List<EmpleadoDto> empleados = elementos
            .Select(empleado => MapeadorEmpleados.ConvertirADto(
                empleado,
                registroTiposEmpleado.ObtenerPorClave(empleado.ClaveTipo)))
            .ToList();

        return new ResultadoPaginado<EmpleadoDto>(empleados, totalRegistros, filtro.NumeroPagina, filtro.TamanoPagina);
    }

    public async Task<EmpleadoDto> ObtenerPorIdAsync(int identificador, CancellationToken cancelacion = default)
    {
        Empleado empleado = await ObtenerEmpleadoOFallarAsync(identificador, cancelacion);
        return MapeadorEmpleados.ConvertirADto(empleado, registroTiposEmpleado.ObtenerPorClave(empleado.ClaveTipo));
    }

    public async Task<EmpleadoDto> CrearAsync(SolicitudEmpleadoDto solicitud, CancellationToken cancelacion = default)
    {
        IDefinicionTipoEmpleado definicion = registroTiposEmpleado.ObtenerPorClave(solicitud.ClaveTipo);
        await ValidarNumeroSeguroSocialUnicoAsync(solicitud.NumeroSeguroSocial, null, cancelacion);

        Empleado empleado = definicion.CrearInstancia();
        AsignarDatosComunes(empleado, solicitud);
        definicion.AsignarValores(empleado, solicitud.ValoresEspecificos);
        empleado.FechaCreacion = proveedorFechaHora.AhoraUtc;
        empleado.FechaActualizacion = proveedorFechaHora.AhoraUtc;

        await repositorioEmpleados.AgregarAsync(empleado, cancelacion);
        await unidadDeTrabajo.GuardarCambiosAsync(cancelacion);

        registrador.LogInformation(
            "Empleado creado. Identificador={Identificador} Tipo={Tipo} SeguroSocial={SeguroSocial}",
            empleado.Id,
            empleado.ClaveTipo,
            empleado.NumeroSeguroSocial);

        return MapeadorEmpleados.ConvertirADto(empleado, definicion);
    }

    public async Task<EmpleadoDto> ActualizarAsync(
        int identificador,
        SolicitudEmpleadoDto solicitud,
        CancellationToken cancelacion = default)
    {
        Empleado empleado = await ObtenerEmpleadoOFallarAsync(identificador, cancelacion);

        if (!string.Equals(empleado.ClaveTipo, solicitud.ClaveTipo, StringComparison.OrdinalIgnoreCase))
        {
            throw new ExcepcionValidacion(
                "No es posible cambiar el tipo de un empleado existente. Elimine el registro y cree uno nuevo.");
        }

        IDefinicionTipoEmpleado definicion = registroTiposEmpleado.ObtenerPorClave(empleado.ClaveTipo);
        await ValidarNumeroSeguroSocialUnicoAsync(solicitud.NumeroSeguroSocial, identificador, cancelacion);

        AsignarDatosComunes(empleado, solicitud);
        definicion.AsignarValores(empleado, solicitud.ValoresEspecificos);
        empleado.FechaActualizacion = proveedorFechaHora.AhoraUtc;

        repositorioEmpleados.Actualizar(empleado);
        await unidadDeTrabajo.GuardarCambiosAsync(cancelacion);

        registrador.LogInformation(
            "Empleado actualizado. Identificador={Identificador} Tipo={Tipo}",
            empleado.Id,
            empleado.ClaveTipo);

        return MapeadorEmpleados.ConvertirADto(empleado, definicion);
    }

    public async Task EliminarAsync(int identificador, CancellationToken cancelacion = default)
    {
        Empleado empleado = await ObtenerEmpleadoOFallarAsync(identificador, cancelacion);

        repositorioEmpleados.Eliminar(empleado);
        await unidadDeTrabajo.GuardarCambiosAsync(cancelacion);

        registrador.LogWarning("Empleado eliminado. Identificador={Identificador}", identificador);
    }

    public Task<IReadOnlyList<string>> ListarDepartamentosAsync(CancellationToken cancelacion = default) =>
        repositorioEmpleados.ListarDepartamentosAsync(cancelacion);

    private static void AsignarDatosComunes(Empleado empleado, SolicitudEmpleadoDto solicitud)
    {
        empleado.PrimerNombre = solicitud.PrimerNombre;
        empleado.ApellidoPaterno = solicitud.ApellidoPaterno;
        empleado.NumeroSeguroSocial = solicitud.NumeroSeguroSocial;
        empleado.Departamento = solicitud.Departamento;
        empleado.Estado = solicitud.Estado;
    }

    private async Task<Empleado> ObtenerEmpleadoOFallarAsync(int identificador, CancellationToken cancelacion)
    {
        Empleado? empleado = await repositorioEmpleados.ObtenerPorIdAsync(identificador, cancelacion);

        if (empleado is null)
        {
            throw new ExcepcionRecursoNoEncontrado(NOMBRE_RECURSO, identificador);
        }

        return empleado;
    }

    private async Task ValidarNumeroSeguroSocialUnicoAsync(
        string numeroSeguroSocial,
        int? identificadorExcluido,
        CancellationToken cancelacion)
    {
        bool existe = await repositorioEmpleados.ExisteNumeroSeguroSocialAsync(
            numeroSeguroSocial,
            identificadorExcluido,
            cancelacion);

        if (existe)
        {
            throw new ExcepcionConflicto(
                $"Ya existe un empleado registrado con el numero de seguro social '{numeroSeguroSocial}'.");
        }
    }
}
