using SB.GestionPagos.Application.Dtos.TiposEmpleado;
using SB.GestionPagos.Domain.Comun;
using SB.GestionPagos.Domain.Entidades;

namespace SB.GestionPagos.Services.TiposEmpleado;

/// <summary>Definicion de captura y armado del empleado asalariado por comision.</summary>
public class DefinicionEmpleadoAsalariadoPorComision : DefinicionTipoEmpleadoBase<EmpleadoAsalariadoPorComision>
{
    public override string ClaveTipo => EmpleadoAsalariadoPorComision.CLAVE_TIPO;

    public override string Nombre => "Asalariado por Comision";

    public override string DescripcionFormula =>
        "Pago = (ventas brutas x tarifa de comision) + salario base + (salario base x " +
        FormateadorFormula.FormatearPorcentaje(ConstantesCalculoPago.PORCENTAJE_BONO_SALARIO_BASE) + ")";

    public override IReadOnlyList<CampoTipoEmpleadoDto> Campos { get; } = new List<CampoTipoEmpleadoDto>
    {
        new CampoTipoEmpleadoDto(
            clave: ClavesCamposEmpleado.VENTAS_BRUTAS,
            etiqueta: "Ventas brutas",
            clase: ClaseCampo.Moneda,
            valorMinimo: ConstantesEmpleado.MONTO_MINIMO_PERMITIDO,
            valorMaximo: null,
            ayuda: "Total vendido por el empleado durante la semana."),
        new CampoTipoEmpleadoDto(
            clave: ClavesCamposEmpleado.TARIFA_COMISION,
            etiqueta: "Tarifa de comision",
            clase: ClaseCampo.Porcentaje,
            valorMinimo: ConstantesEmpleado.MONTO_MINIMO_PERMITIDO,
            valorMaximo: ConstantesEmpleado.TARIFA_COMISION_MAXIMA,
            ayuda: "Parte de la venta que corresponde al empleado."),
        new CampoTipoEmpleadoDto(
            clave: ClavesCamposEmpleado.SALARIO_BASE,
            etiqueta: "Salario base",
            clase: ClaseCampo.Moneda,
            valorMinimo: ConstantesEmpleado.MONTO_MINIMO_PERMITIDO,
            valorMaximo: null,
            ayuda: "Salario fijo garantizado. Genera ademas un bono porcentual adicional.")
    };

    protected override void AsignarValoresTipados(
        EmpleadoAsalariadoPorComision empleado,
        IReadOnlyDictionary<string, decimal> valores)
    {
        empleado.VentasBrutas = valores[ClavesCamposEmpleado.VENTAS_BRUTAS];
        empleado.TarifaComision = valores[ClavesCamposEmpleado.TARIFA_COMISION];
        empleado.SalarioBase = valores[ClavesCamposEmpleado.SALARIO_BASE];
    }

    protected override IDictionary<string, decimal> ObtenerValoresTipados(EmpleadoAsalariadoPorComision empleado) =>
        new Dictionary<string, decimal>
        {
            [ClavesCamposEmpleado.VENTAS_BRUTAS] = empleado.VentasBrutas,
            [ClavesCamposEmpleado.TARIFA_COMISION] = empleado.TarifaComision,
            [ClavesCamposEmpleado.SALARIO_BASE] = empleado.SalarioBase
        };
}
