using SB.GestionPagos.Application.Dtos.Comun;
using SB.GestionPagos.Application.Dtos.Empleados;
using SB.GestionPagos.Application.Excepciones;
using SB.GestionPagos.Domain.Entidades;
using SB.GestionPagos.Domain.Enumeraciones;
using SB.GestionPagos.Infrastructure.Persistencia;
using SB.GestionPagos.Infrastructure.Persistencia.Repositorios;
using SB.GestionPagos.Services.Empleados;
using SB.GestionPagos.Services.TiposEmpleado;
using SB.GestionPagos.Tests.Comun;
using Xunit;

namespace SB.GestionPagos.Tests.Servicios;

/// <summary>
/// Pruebas del mantenimiento de empleados sobre una base de datos relacional
/// efimera: cubren el alta, la actualizacion con recalculo, los filtros de consulta
/// (RF-04) y las reglas de unicidad.
/// </summary>
public class ServicioEmpleadosTests : IDisposable
{
    private readonly ContextoDePrueba contextoDePrueba = new ContextoDePrueba();

    [Fact]
    public async Task CrearAsync_PersisteElEmpleadoYDevuelveSuPagoCalculado()
    {
        ServicioEmpleados servicio = ConstruirServicio();

        EmpleadoDto empleado = await servicio.CrearAsync(ConstruirSolicitudPorHoras(horasTrabajadas: 46m));

        Assert.True(empleado.Id > 0);
        Assert.Equal(24500m, empleado.PagoSemanal);
        Assert.Equal(2, empleado.ConceptosPago.Count);
    }

    [Fact]
    public async Task ActualizarAsync_RecalculaElPagoConLosNuevosDatos()
    {
        ServicioEmpleados servicio = ConstruirServicio();
        EmpleadoDto empleado = await servicio.CrearAsync(ConstruirSolicitudPorHoras(horasTrabajadas: 46m));

        SolicitudEmpleadoDto solicitud = ConstruirSolicitudPorHoras(horasTrabajadas: 30m);
        EmpleadoDto actualizado = await servicio.ActualizarAsync(empleado.Id, solicitud);

        Assert.Equal(15000m, actualizado.PagoSemanal);
        Assert.Single(actualizado.ConceptosPago);
    }

    [Fact]
    public async Task CrearAsync_ConNumeroDeSeguroSocialRepetido_LanzaConflicto()
    {
        ServicioEmpleados servicio = ConstruirServicio();
        await servicio.CrearAsync(ConstruirSolicitudPorHoras(horasTrabajadas: 40m));

        await Assert.ThrowsAsync<ExcepcionConflicto>(
            () => servicio.CrearAsync(ConstruirSolicitudPorHoras(horasTrabajadas: 20m)));
    }

    [Fact]
    public async Task CrearAsync_ConUnTipoInexistente_LanzaValidacion()
    {
        ServicioEmpleados servicio = ConstruirServicio();
        SolicitudEmpleadoDto solicitud = ConstruirSolicitudPorHoras(horasTrabajadas: 40m);
        solicitud.ClaveTipo = "TipoQueNoExiste";

        await Assert.ThrowsAsync<ExcepcionValidacion>(() => servicio.CrearAsync(solicitud));
    }

    [Fact]
    public async Task ObtenerPorIdAsync_ConUnIdentificadorInexistente_LanzaNoEncontrado()
    {
        ServicioEmpleados servicio = ConstruirServicio();

        await Assert.ThrowsAsync<ExcepcionRecursoNoEncontrado>(() => servicio.ObtenerPorIdAsync(9999));
    }

    [Fact]
    public async Task ListarAsync_FiltraPorNombreDepartamentoYEstado()
    {
        await SembrarEmpleadosDePruebaAsync();
        ServicioEmpleados servicio = ConstruirServicio();

        ResultadoPaginado<EmpleadoDto> porNombre = await servicio.ListarAsync(
            new FiltroEmpleadosDto { Nombre = "san" });
        ResultadoPaginado<EmpleadoDto> porDepartamento = await servicio.ListarAsync(
            new FiltroEmpleadosDto { Departamento = "Ventas" });
        ResultadoPaginado<EmpleadoDto> porEstado = await servicio.ListarAsync(
            new FiltroEmpleadosDto { Estado = EstadoEmpleado.Inactivo });

        Assert.Equal(1, porNombre.TotalRegistros);
        Assert.Equal("Maria Santana", porNombre.Elementos[0].NombreCompleto);
        Assert.Equal(2, porDepartamento.TotalRegistros);
        Assert.Equal(1, porEstado.TotalRegistros);
    }

    [Fact]
    public async Task ListarAsync_DevuelveLaPaginaSolicitadaYElTotalCompleto()
    {
        await SembrarEmpleadosDePruebaAsync();
        ServicioEmpleados servicio = ConstruirServicio();

        ResultadoPaginado<EmpleadoDto> pagina = await servicio.ListarAsync(
            new FiltroEmpleadosDto { NumeroPagina = 1, TamanoPagina = 2 });

        Assert.Equal(2, pagina.Elementos.Count);
        Assert.Equal(3, pagina.TotalRegistros);
        Assert.Equal(2, pagina.TotalPaginas);
    }

    [Fact]
    public async Task EliminarAsync_QuitaElRegistroDeLaBaseDeDatos()
    {
        ServicioEmpleados servicio = ConstruirServicio();
        EmpleadoDto empleado = await servicio.CrearAsync(ConstruirSolicitudPorHoras(horasTrabajadas: 40m));

        await servicio.EliminarAsync(empleado.Id);

        await Assert.ThrowsAsync<ExcepcionRecursoNoEncontrado>(() => servicio.ObtenerPorIdAsync(empleado.Id));
    }

    public void Dispose() => contextoDePrueba.Dispose();

    private ServicioEmpleados ConstruirServicio() => new ServicioEmpleados(
        new RepositorioEmpleados(contextoDePrueba.Contexto),
        new UnidadDeTrabajo(contextoDePrueba.Contexto),
        contextoDePrueba.RegistroTiposEmpleado,
        contextoDePrueba.ProveedorFechaHora,
        ContextoDePrueba.CrearRegistrador<ServicioEmpleados>());

    private static SolicitudEmpleadoDto ConstruirSolicitudPorHoras(decimal horasTrabajadas) => new SolicitudEmpleadoDto
    {
        ClaveTipo = EmpleadoPorHoras.CLAVE_TIPO,
        PrimerNombre = "Ana",
        ApellidoPaterno = "Reyes",
        NumeroSeguroSocial = "001-0000004",
        Departamento = "Operaciones",
        Estado = EstadoEmpleado.Activo,
        ValoresEspecificos = new Dictionary<string, decimal>
        {
            [ClavesCamposEmpleado.SUELDO_POR_HORA] = 500m,
            [ClavesCamposEmpleado.HORAS_TRABAJADAS] = horasTrabajadas
        }
    };

    private async Task SembrarEmpleadosDePruebaAsync()
    {
        contextoDePrueba.Contexto.Empleados.AddRange(
            new EmpleadoAsalariado
            {
                PrimerNombre = "Maria",
                ApellidoPaterno = "Santana",
                NumeroSeguroSocial = "001-0000010",
                Departamento = "Ventas",
                Estado = EstadoEmpleado.Activo,
                SalarioSemanal = 30000m
            },
            new EmpleadoPorComision
            {
                PrimerNombre = "Jose",
                ApellidoPaterno = "Fernandez",
                NumeroSeguroSocial = "001-0000011",
                Departamento = "Ventas",
                Estado = EstadoEmpleado.Activo,
                VentasBrutas = 100000m,
                TarifaComision = 0.05m
            },
            new EmpleadoPorHoras
            {
                PrimerNombre = "Luis",
                ApellidoPaterno = "Mercedes",
                NumeroSeguroSocial = "001-0000012",
                Departamento = "Operaciones",
                Estado = EstadoEmpleado.Inactivo,
                SueldoPorHora = 400m,
                HorasTrabajadas = 20m
            });

        await contextoDePrueba.Contexto.SaveChangesAsync();
    }
}
