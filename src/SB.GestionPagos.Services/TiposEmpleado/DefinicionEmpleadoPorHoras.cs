using SB.GestionPagos.Application.Dtos.TiposEmpleado;
using SB.GestionPagos.Domain.Comun;
using SB.GestionPagos.Domain.Entidades;

namespace SB.GestionPagos.Services.TiposEmpleado;

/// <summary>Definicion de captura y armado del empleado por horas.</summary>
public class DefinicionEmpleadoPorHoras : DefinicionTipoEmpleadoBase<EmpleadoPorHoras>
{
    public override string ClaveTipo => EmpleadoPorHoras.CLAVE_TIPO;

    public override string Nombre => "Por Horas";

    public override string DescripcionFormula =>
        "Pago = sueldo por hora x horas trabajadas. Las horas que exceden " +
        FormateadorFormula.FormatearNumero(ConstantesCalculoPago.HORAS_SEMANALES_REGULARES) +
        " se pagan al factor " +
        FormateadorFormula.FormatearNumero(ConstantesCalculoPago.FACTOR_HORAS_EXTRA) + ".";

    public override IReadOnlyList<CampoTipoEmpleadoDto> Campos { get; } = new List<CampoTipoEmpleadoDto>
    {
        new CampoTipoEmpleadoDto(
            clave: ClavesCamposEmpleado.SUELDO_POR_HORA,
            etiqueta: "Sueldo por hora",
            clase: ClaseCampo.Moneda,
            valorMinimo: ConstantesEmpleado.MONTO_MINIMO_PERMITIDO,
            valorMaximo: null,
            ayuda: "Tarifa que se paga por cada hora regular trabajada."),
        new CampoTipoEmpleadoDto(
            clave: ClavesCamposEmpleado.HORAS_TRABAJADAS,
            etiqueta: "Horas trabajadas",
            clase: ClaseCampo.Cantidad,
            valorMinimo: ConstantesEmpleado.MONTO_MINIMO_PERMITIDO,
            valorMaximo: ConstantesEmpleado.HORAS_MAXIMAS_SEMANALES,
            ayuda: "Horas de la semana. Las que excedan la jornada regular se pagan como horas extra.")
    };

    protected override void AsignarValoresTipados(EmpleadoPorHoras empleado, IReadOnlyDictionary<string, decimal> valores)
    {
        empleado.SueldoPorHora = valores[ClavesCamposEmpleado.SUELDO_POR_HORA];
        empleado.HorasTrabajadas = valores[ClavesCamposEmpleado.HORAS_TRABAJADAS];
    }

    protected override IDictionary<string, decimal> ObtenerValoresTipados(EmpleadoPorHoras empleado) =>
        new Dictionary<string, decimal>
        {
            [ClavesCamposEmpleado.SUELDO_POR_HORA] = empleado.SueldoPorHora,
            [ClavesCamposEmpleado.HORAS_TRABAJADAS] = empleado.HorasTrabajadas
        };
}
