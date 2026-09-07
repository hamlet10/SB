using System.Diagnostics;
using System.Text;
using SB.GestionPagos.Application.Dtos.Reportes;
using SB.GestionPagos.Domain.Entidades;
using SB.GestionPagos.Domain.Enumeraciones;
using SB.GestionPagos.Infrastructure.Persistencia.Repositorios;
using SB.GestionPagos.Services.Reportes;
using SB.GestionPagos.Tests.Comun;
using Xunit;

namespace SB.GestionPagos.Tests.Servicios;

/// <summary>
/// Pruebas del reporte semanal (RF-06) y del requisito de rendimiento que exige
/// procesar mil empleados en menos de dos segundos (RNF-04).
/// </summary>
public class ServicioReportesTests : IDisposable
{
    private const int CANTIDAD_EMPLEADOS_PRUEBA_RENDIMIENTO = 1000;
    private const int MILISEGUNDOS_MAXIMOS_PERMITIDOS = 2000;

    private readonly ContextoDePrueba contextoDePrueba = new ContextoDePrueba();

    [Fact]
    public async Task GenerarReporteSemanalAsync_UsaLaSemanaDeLunesADomingoDeLaFechaDeReferencia()
    {
        ServicioReportes servicio = ConstruirServicio();

        ReporteSemanalDto reporte = await servicio.GenerarReporteSemanalAsync(new FiltroReporteSemanalDto
        {
            FechaReferencia = ProveedorFechaHoraFijo.FECHA_FIJA,
            Estado = null
        });

        Assert.Equal(DayOfWeek.Monday, reporte.FechaInicioSemana.DayOfWeek);
        Assert.Equal(DayOfWeek.Sunday, reporte.FechaFinSemana.DayOfWeek);
        Assert.Equal(new DateTime(2025, 9, 8), reporte.FechaInicioSemana);
        Assert.Equal(new DateTime(2025, 9, 14), reporte.FechaFinSemana);
    }

    [Fact]
    public async Task GenerarReporteSemanalAsync_DetallaElCalculoYTotalizaPorTipoDeContrato()
    {
        await SembrarEmpleadosAsync();
        ServicioReportes servicio = ConstruirServicio();

        ReporteSemanalDto reporte = await servicio.GenerarReporteSemanalAsync(new FiltroReporteSemanalDto
        {
            FechaReferencia = ProveedorFechaHoraFijo.FECHA_FIJA,
            Estado = EstadoEmpleado.Activo
        });

        Assert.Equal(3, reporte.CantidadEmpleados);
        Assert.Equal(3, reporte.ResumenPorTipo.Count);
        Assert.Equal(reporte.TotalGeneral, reporte.Lineas.Sum(linea => linea.PagoSemanal));
        Assert.All(reporte.Lineas, linea => Assert.NotEmpty(linea.ConceptosPago));

        LineaReporteSemanalDto lineaPorHoras = reporte.Lineas.Single(
            linea => linea.ClaveTipo == EmpleadoPorHoras.CLAVE_TIPO);

        Assert.Equal(2, lineaPorHoras.ConceptosPago.Count);
        Assert.Equal(24500m, lineaPorHoras.PagoSemanal);
    }

    [Fact]
    public async Task GenerarReporteSemanalAsync_ExcluyeALosEmpleadosInactivosCuandoSeFiltraPorEstado()
    {
        await SembrarEmpleadosAsync();
        ServicioReportes servicio = ConstruirServicio();

        ReporteSemanalDto soloActivos = await servicio.GenerarReporteSemanalAsync(new FiltroReporteSemanalDto
        {
            Estado = EstadoEmpleado.Activo
        });
        ReporteSemanalDto todos = await servicio.GenerarReporteSemanalAsync(new FiltroReporteSemanalDto
        {
            Estado = null
        });

        Assert.Equal(3, soloActivos.CantidadEmpleados);
        Assert.Equal(4, todos.CantidadEmpleados);
    }

    [Fact]
    public async Task ExportarReporteSemanalAsync_GeneraUnArchivoConUnaFilaPorConcepto()
    {
        await SembrarEmpleadosAsync();
        ServicioReportes servicio = ConstruirServicio();

        (string nombreArchivo, byte[] contenido) = await servicio.ExportarReporteSemanalAsync(
            new FiltroReporteSemanalDto { Estado = EstadoEmpleado.Activo });

        string texto = Encoding.UTF8.GetString(contenido);

        Assert.EndsWith(".csv", nombreArchivo);
        Assert.Contains("Detalle del calculo", texto);
        Assert.Contains("Horas extra", texto);
        Assert.Contains("Total general", texto);
    }

    [Fact]
    public async Task GenerarReporteSemanalAsync_ProcesaMilEmpleadosEnMenosDeDosSegundos()
    {
        await SembrarEmpleadosMasivosAsync(CANTIDAD_EMPLEADOS_PRUEBA_RENDIMIENTO);
        ServicioReportes servicio = ConstruirServicio();

        var cronometro = Stopwatch.StartNew();
        ReporteSemanalDto reporte = await servicio.GenerarReporteSemanalAsync(new FiltroReporteSemanalDto
        {
            Estado = EstadoEmpleado.Activo
        });
        cronometro.Stop();

        Assert.Equal(CANTIDAD_EMPLEADOS_PRUEBA_RENDIMIENTO, reporte.CantidadEmpleados);
        Assert.True(
            cronometro.ElapsedMilliseconds < MILISEGUNDOS_MAXIMOS_PERMITIDOS,
            $"El reporte tardo {cronometro.ElapsedMilliseconds} ms, por encima del maximo de {MILISEGUNDOS_MAXIMOS_PERMITIDOS} ms.");
    }

    public void Dispose() => contextoDePrueba.Dispose();

    private ServicioReportes ConstruirServicio() => new ServicioReportes(
        new RepositorioEmpleados(contextoDePrueba.Contexto),
        contextoDePrueba.RegistroTiposEmpleado,
        contextoDePrueba.ProveedorFechaHora,
        ContextoDePrueba.CrearRegistrador<ServicioReportes>());

    private async Task SembrarEmpleadosAsync()
    {
        contextoDePrueba.Contexto.Empleados.AddRange(
            new EmpleadoAsalariado
            {
                PrimerNombre = "Carlos",
                ApellidoPaterno = "Guzman",
                NumeroSeguroSocial = "001-0000001",
                Departamento = "Tecnologia",
                Estado = EstadoEmpleado.Activo,
                SalarioSemanal = 35000m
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
            });

        await contextoDePrueba.Contexto.SaveChangesAsync();
    }

    private async Task SembrarEmpleadosMasivosAsync(int cantidad)
    {
        var empleados = new List<Empleado>(cantidad);

        for (int indice = 0; indice < cantidad; indice++)
        {
            empleados.Add(new EmpleadoPorHoras
            {
                PrimerNombre = $"Empleado{indice}",
                ApellidoPaterno = $"Apellido{indice}",
                NumeroSeguroSocial = $"002-{indice:D7}",
                Departamento = "Operaciones",
                Estado = EstadoEmpleado.Activo,
                SueldoPorHora = 350m,
                HorasTrabajadas = 45m
            });
        }

        contextoDePrueba.Contexto.Empleados.AddRange(empleados);
        await contextoDePrueba.Contexto.SaveChangesAsync();
    }
}
