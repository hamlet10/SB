using SB.GestionPagos.Application.Dtos.TiposEmpleado;

namespace SB.GestionPagos.Application.Contratos.Servicios;

public interface IServicioTiposEmpleado
{
    IReadOnlyList<DefinicionTipoEmpleadoDto> ListarTipos();
}
