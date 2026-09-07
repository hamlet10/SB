using SB.GestionPagos.Application.Dtos.TiposEmpleado;
using SB.GestionPagos.Domain.Comun;
using SB.GestionPagos.Domain.Entidades;

namespace SB.GestionPagos.Services.TiposEmpleado;

/// <summary>Definicion de captura y armado del empleado asalariado.</summary>
public class DefinicionEmpleadoAsalariado : DefinicionTipoEmpleadoBase<EmpleadoAsalariado>
{
    public override string ClaveTipo => EmpleadoAsalariado.CLAVE_TIPO;

    public override string Nombre => "Asalariado";

    public override string DescripcionFormula => "Pago = salario semanal";

    public override IReadOnlyList<CampoTipoEmpleadoDto> Campos { get; } = new List<CampoTipoEmpleadoDto>
    {
        new CampoTipoEmpleadoDto(
            clave: ClavesCamposEmpleado.SALARIO_SEMANAL,
            etiqueta: "Salario semanal",
            clase: ClaseCampo.Moneda,
            valorMinimo: ConstantesEmpleado.MONTO_MINIMO_PERMITIDO,
            valorMaximo: null,
            ayuda: "Monto fijo que recibe el empleado cada semana.")
    };

    protected override void AsignarValoresTipados(EmpleadoAsalariado empleado, IReadOnlyDictionary<string, decimal> valores)
    {
        empleado.SalarioSemanal = valores[ClavesCamposEmpleado.SALARIO_SEMANAL];
    }

    protected override IDictionary<string, decimal> ObtenerValoresTipados(EmpleadoAsalariado empleado) =>
        new Dictionary<string, decimal>
        {
            [ClavesCamposEmpleado.SALARIO_SEMANAL] = empleado.SalarioSemanal
        };
}
