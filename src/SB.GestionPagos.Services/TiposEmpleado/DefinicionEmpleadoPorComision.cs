using SB.GestionPagos.Application.Dtos.TiposEmpleado;
using SB.GestionPagos.Domain.Comun;
using SB.GestionPagos.Domain.Entidades;

namespace SB.GestionPagos.Services.TiposEmpleado;

/// <summary>Definicion de captura y armado del empleado por comision.</summary>
public class DefinicionEmpleadoPorComision : DefinicionTipoEmpleadoBase<EmpleadoPorComision>
{
    public override string ClaveTipo => EmpleadoPorComision.CLAVE_TIPO;

    public override string Nombre => "Por Comision";

    public override string DescripcionFormula => "Pago = ventas brutas x tarifa de comision";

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
            ayuda: "Parte de la venta que corresponde al empleado.")
    };

    protected override void AsignarValoresTipados(EmpleadoPorComision empleado, IReadOnlyDictionary<string, decimal> valores)
    {
        empleado.VentasBrutas = valores[ClavesCamposEmpleado.VENTAS_BRUTAS];
        empleado.TarifaComision = valores[ClavesCamposEmpleado.TARIFA_COMISION];
    }

    protected override IDictionary<string, decimal> ObtenerValoresTipados(EmpleadoPorComision empleado) =>
        new Dictionary<string, decimal>
        {
            [ClavesCamposEmpleado.VENTAS_BRUTAS] = empleado.VentasBrutas,
            [ClavesCamposEmpleado.TARIFA_COMISION] = empleado.TarifaComision
        };
}
