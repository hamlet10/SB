using SB.GestionPagos.Domain.Comun;
using SB.GestionPagos.Domain.Entidades;
using SB.GestionPagos.Domain.Excepciones;
using SB.GestionPagos.Domain.ObjetosValor;
using Xunit;

namespace SB.GestionPagos.Tests.Dominio;

/// <summary>
/// Pruebas de las cuatro formulas de calculo de pago semanal (RF-03) y del corte
/// de la jornada regular. Son pruebas puras de dominio: no requieren base de datos
/// ni contenedor de dependencias (RNF-05).
/// </summary>
public class CalculoPagoSemanalTests
{
    private const string PRIMER_NOMBRE_PRUEBA = "Juan";
    private const string APELLIDO_PRUEBA = "Perez";
    private const string SEGURO_SOCIAL_PRUEBA = "001-0000001";
    private const string DEPARTAMENTO_PRUEBA = "Operaciones";

    [Fact]
    public void EmpleadoAsalariado_DevuelveElSalarioSemanalComoPagoTotal()
    {
        var empleado = ConstruirEmpleado(new EmpleadoAsalariado { SalarioSemanal = 32500m });

        DetallePagoSemanal detalle = empleado.CalcularPagoSemanal();

        Assert.Equal(32500m, detalle.Total);
        Assert.Single(detalle.Conceptos);
    }

    [Theory]
    [InlineData(0, 500, 0)]
    [InlineData(20, 500, 10000)]
    [InlineData(39.5, 400, 15800)]
    public void EmpleadoPorHoras_SinExcederLaJornadaRegular_PagaTarifaSimple(
        decimal horasTrabajadas,
        decimal sueldoPorHora,
        decimal pagoEsperado)
    {
        var empleado = ConstruirEmpleado(new EmpleadoPorHoras
        {
            SueldoPorHora = sueldoPorHora,
            HorasTrabajadas = horasTrabajadas
        });

        DetallePagoSemanal detalle = empleado.CalcularPagoSemanal();

        Assert.Equal(pagoEsperado, detalle.Total);
        Assert.Single(detalle.Conceptos);
    }

    [Fact]
    public void EmpleadoPorHoras_ExactamenteEnElLimiteDeLaJornada_NoGeneraHorasExtra()
    {
        var empleado = ConstruirEmpleado(new EmpleadoPorHoras
        {
            SueldoPorHora = 500m,
            HorasTrabajadas = ConstantesCalculoPago.HORAS_SEMANALES_REGULARES
        });

        DetallePagoSemanal detalle = empleado.CalcularPagoSemanal();

        Assert.Equal(20000m, detalle.Total);
        Assert.Single(detalle.Conceptos);
        Assert.Equal("Horas regulares", detalle.Conceptos[0].Descripcion);
    }

    [Theory]
    [InlineData(41, 500, 20750)]
    [InlineData(46, 500, 24500)]
    [InlineData(52, 300, 17400)]
    public void EmpleadoPorHoras_AlSuperarLaJornadaRegular_PagaLasHorasExtraConRecargo(
        decimal horasTrabajadas,
        decimal sueldoPorHora,
        decimal pagoEsperado)
    {
        var empleado = ConstruirEmpleado(new EmpleadoPorHoras
        {
            SueldoPorHora = sueldoPorHora,
            HorasTrabajadas = horasTrabajadas
        });

        DetallePagoSemanal detalle = empleado.CalcularPagoSemanal();

        Assert.Equal(pagoEsperado, detalle.Total);
        Assert.Equal(2, detalle.Conceptos.Count);
        Assert.Equal("Horas extra", detalle.Conceptos[1].Descripcion);
    }

    [Fact]
    public void EmpleadoPorComision_PagaLaProporcionAcordadaSobreLasVentas()
    {
        var empleado = ConstruirEmpleado(new EmpleadoPorComision
        {
            VentasBrutas = 480000m,
            TarifaComision = 0.055m
        });

        DetallePagoSemanal detalle = empleado.CalcularPagoSemanal();

        Assert.Equal(26400m, detalle.Total);
    }

    [Fact]
    public void EmpleadoAsalariadoPorComision_SumaComisionSalarioBaseYBono()
    {
        var empleado = ConstruirEmpleado(new EmpleadoAsalariadoPorComision
        {
            VentasBrutas = 610000m,
            TarifaComision = 0.04m,
            SalarioBase = 22000m
        });

        DetallePagoSemanal detalle = empleado.CalcularPagoSemanal();

        // 24,400 de comision + 22,000 de salario base + 2,200 de bono.
        Assert.Equal(48600m, detalle.Total);
        Assert.Equal(3, detalle.Conceptos.Count);
        Assert.Equal(2200m, detalle.Conceptos[2].Monto);
    }

    [Fact]
    public void ElDesglosePresentaLosConceptosQueExigeElReporte()
    {
        var empleado = ConstruirEmpleado(new EmpleadoPorHoras
        {
            SueldoPorHora = 500m,
            HorasTrabajadas = 46m
        });

        DetallePagoSemanal detalle = empleado.CalcularPagoSemanal();

        Assert.All(detalle.Conceptos, concepto =>
        {
            Assert.False(string.IsNullOrWhiteSpace(concepto.Descripcion));
            Assert.False(string.IsNullOrWhiteSpace(concepto.Formula));
        });

        Assert.Equal(detalle.Total, detalle.Conceptos.Sum(concepto => concepto.Monto));
    }

    [Fact]
    public void UnMontoNegativo_EsRechazadoPorLaInvarianteDelDominio()
    {
        var empleado = new EmpleadoAsalariado();

        Assert.Throws<ExcepcionReglaDominio>(() => empleado.SalarioSemanal = -1m);
    }

    [Fact]
    public void UnaTarifaDeComisionFueraDeRango_EsRechazadaPorLaInvarianteDelDominio()
    {
        var empleado = new EmpleadoPorComision();

        Assert.Throws<ExcepcionReglaDominio>(() => empleado.TarifaComision = 1.5m);
    }

    [Fact]
    public void UnCampoDeTextoVacio_EsRechazadoPorLaInvarianteDelDominio()
    {
        var empleado = new EmpleadoAsalariado();

        Assert.Throws<ExcepcionReglaDominio>(() => empleado.PrimerNombre = "   ");
    }

    private static TEmpleado ConstruirEmpleado<TEmpleado>(TEmpleado empleado) where TEmpleado : Empleado
    {
        empleado.PrimerNombre = PRIMER_NOMBRE_PRUEBA;
        empleado.ApellidoPaterno = APELLIDO_PRUEBA;
        empleado.NumeroSeguroSocial = SEGURO_SOCIAL_PRUEBA;
        empleado.Departamento = DEPARTAMENTO_PRUEBA;

        return empleado;
    }
}
