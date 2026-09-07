using SB.GestionPagos.Application.Dtos.TiposEmpleado;
using SB.GestionPagos.Domain.Entidades;

namespace SB.GestionPagos.Application.Contratos.TiposEmpleado;

public interface IDefinicionTipoEmpleado
{
    string ClaveTipo { get; }

    string Nombre { get; }

    string DescripcionFormula { get; }

    IReadOnlyList<CampoTipoEmpleadoDto> Campos { get; }

    Empleado CrearInstancia();

    void AsignarValores(Empleado empleado, IReadOnlyDictionary<string, decimal> valores);

    IDictionary<string, decimal> ObtenerValores(Empleado empleado);
}
