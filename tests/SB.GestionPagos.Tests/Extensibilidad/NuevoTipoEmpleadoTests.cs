using Microsoft.Extensions.DependencyInjection;
using SB.GestionPagos.Application.Contratos.Servicios;
using SB.GestionPagos.Application.Contratos.TiposEmpleado;
using SB.GestionPagos.Application.Dtos.TiposEmpleado;
using SB.GestionPagos.Domain.Comun;
using SB.GestionPagos.Domain.Entidades;
using SB.GestionPagos.Domain.ObjetosValor;
using SB.GestionPagos.Services;
using SB.GestionPagos.Services.TiposEmpleado;
using Xunit;

namespace SB.GestionPagos.Tests.Extensibilidad;

/// <summary>
/// Verifica el requisito de escalabilidad (RNF-02): incorporar un quinto tipo de
/// empleado con su propia formula debe lograrse agregando clases nuevas y una linea
/// de registro, sin modificar ninguna clase existente.
/// <para>
/// El tipo "Por Proyecto" definido en este archivo no existe en el codigo de
/// produccion: se declara aqui, se registra en el contenedor y el sistema lo expone
/// y lo calcula sin ningun cambio adicional.
/// </para>
/// </summary>
public class NuevoTipoEmpleadoTests
{
    [Fact]
    public void UnTipoNuevoQuedaDisponibleSoloConRegistrarloEnElContenedor()
    {
        ServiceProvider proveedor = ConstruirContenedorConTipoAdicional();
        var servicioTipos = proveedor.GetRequiredService<IServicioTiposEmpleado>();

        IReadOnlyList<DefinicionTipoEmpleadoDto> tipos = servicioTipos.ListarTipos();

        Assert.Equal(5, tipos.Count);
        Assert.Contains(tipos, tipo => tipo.ClaveTipo == EmpleadoPorProyecto.CLAVE_TIPO);
    }

    [Fact]
    public void ElTipoNuevoPublicaSusPropiosCamposDeCaptura()
    {
        ServiceProvider proveedor = ConstruirContenedorConTipoAdicional();
        var registro = proveedor.GetRequiredService<IRegistroTiposEmpleado>();

        IDefinicionTipoEmpleado definicion = registro.ObtenerPorClave(EmpleadoPorProyecto.CLAVE_TIPO);

        Assert.Equal(2, definicion.Campos.Count);
        Assert.Contains(definicion.Campos, campo => campo.Clave == DefinicionEmpleadoPorProyecto.CLAVE_CAMPO_MONTO_PROYECTO);
    }

    [Fact]
    public void ElTipoNuevoSeConstruyeYCalculaConSuPropiaFormula()
    {
        ServiceProvider proveedor = ConstruirContenedorConTipoAdicional();
        var registro = proveedor.GetRequiredService<IRegistroTiposEmpleado>();
        IDefinicionTipoEmpleado definicion = registro.ObtenerPorClave(EmpleadoPorProyecto.CLAVE_TIPO);

        Empleado empleado = definicion.CrearInstancia();
        empleado.PrimerNombre = "Ramon";
        empleado.ApellidoPaterno = "Batista";
        empleado.NumeroSeguroSocial = "001-0000500";
        empleado.Departamento = "Proyectos";

        definicion.AsignarValores(empleado, new Dictionary<string, decimal>
        {
            [DefinicionEmpleadoPorProyecto.CLAVE_CAMPO_MONTO_PROYECTO] = 120000m,
            [DefinicionEmpleadoPorProyecto.CLAVE_CAMPO_SEMANAS_PROYECTO] = 4m
        });

        DetallePagoSemanal detalle = empleado.CalcularPagoSemanal();

        Assert.Equal(30000m, detalle.Total);
    }

    /// <summary>
    /// Reproduce el registro de produccion y le agrega una sola linea con el tipo nuevo.
    /// </summary>
    private static ServiceProvider ConstruirContenedorConTipoAdicional()
    {
        var servicios = new ServiceCollection();
        servicios.AgregarCapaServicios();
        servicios.AddSingleton<IDefinicionTipoEmpleado, DefinicionEmpleadoPorProyecto>();

        return servicios.BuildServiceProvider();
    }
}

/// <summary>Tipo de empleado adicional usado unicamente por las pruebas de extensibilidad.</summary>
public class EmpleadoPorProyecto : Empleado
{
    public const string CLAVE_TIPO = "PorProyecto";

    public decimal MontoProyecto { get; set; }

    public decimal SemanasProyecto { get; set; }

    public override string ClaveTipo => CLAVE_TIPO;

    public override string NombreTipo => "Por Proyecto";

    public override DetallePagoSemanal CalcularPagoSemanal()
    {
        decimal montoSemanal = SemanasProyecto <= decimal.Zero
            ? decimal.Zero
            : MontoProyecto / SemanasProyecto;

        return new DetallePagoSemanal(new[]
        {
            new ConceptoPago(
                descripcion: "Prorrateo del proyecto",
                formula: $"{FormateadorFormula.FormatearMoneda(MontoProyecto)} / {FormateadorFormula.FormatearNumero(SemanasProyecto)} semanas",
                monto: montoSemanal)
        });
    }
}

/// <summary>Definicion de captura del tipo de empleado adicional de las pruebas.</summary>
public class DefinicionEmpleadoPorProyecto : DefinicionTipoEmpleadoBase<EmpleadoPorProyecto>
{
    public const string CLAVE_CAMPO_MONTO_PROYECTO = "montoProyecto";
    public const string CLAVE_CAMPO_SEMANAS_PROYECTO = "semanasProyecto";

    public override string ClaveTipo => EmpleadoPorProyecto.CLAVE_TIPO;

    public override string Nombre => "Por Proyecto";

    public override string DescripcionFormula => "Pago = monto del proyecto / semanas del proyecto";

    public override IReadOnlyList<CampoTipoEmpleadoDto> Campos { get; } = new List<CampoTipoEmpleadoDto>
    {
        new CampoTipoEmpleadoDto(
            clave: CLAVE_CAMPO_MONTO_PROYECTO,
            etiqueta: "Monto del proyecto",
            clase: ClaseCampo.Moneda,
            valorMinimo: ConstantesEmpleado.MONTO_MINIMO_PERMITIDO,
            valorMaximo: null,
            ayuda: "Monto total pactado por el proyecto."),
        new CampoTipoEmpleadoDto(
            clave: CLAVE_CAMPO_SEMANAS_PROYECTO,
            etiqueta: "Semanas del proyecto",
            clase: ClaseCampo.Cantidad,
            valorMinimo: ConstantesEmpleado.MONTO_MINIMO_PERMITIDO,
            valorMaximo: null,
            ayuda: "Cantidad de semanas en las que se distribuye el monto.")
    };

    protected override void AsignarValoresTipados(
        EmpleadoPorProyecto empleado,
        IReadOnlyDictionary<string, decimal> valores)
    {
        empleado.MontoProyecto = valores[CLAVE_CAMPO_MONTO_PROYECTO];
        empleado.SemanasProyecto = valores[CLAVE_CAMPO_SEMANAS_PROYECTO];
    }

    protected override IDictionary<string, decimal> ObtenerValoresTipados(EmpleadoPorProyecto empleado) =>
        new Dictionary<string, decimal>
        {
            [CLAVE_CAMPO_MONTO_PROYECTO] = empleado.MontoProyecto,
            [CLAVE_CAMPO_SEMANAS_PROYECTO] = empleado.SemanasProyecto
        };
}
