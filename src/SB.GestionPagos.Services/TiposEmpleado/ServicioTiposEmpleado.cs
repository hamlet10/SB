using SB.GestionPagos.Application.Contratos.Servicios;
using SB.GestionPagos.Application.Contratos.TiposEmpleado;
using SB.GestionPagos.Application.Dtos.TiposEmpleado;

namespace SB.GestionPagos.Services.TiposEmpleado;

public class ServicioTiposEmpleado : IServicioTiposEmpleado
{
    private readonly IRegistroTiposEmpleado registroTiposEmpleado;

    public ServicioTiposEmpleado(IRegistroTiposEmpleado registroTiposEmpleado)
    {
        this.registroTiposEmpleado = registroTiposEmpleado;
    }

    public IReadOnlyList<DefinicionTipoEmpleadoDto> ListarTipos() =>
        registroTiposEmpleado.ObtenerTodas()
            .Select(definicion => new DefinicionTipoEmpleadoDto(
                definicion.ClaveTipo,
                definicion.Nombre,
                definicion.DescripcionFormula,
                definicion.Campos))
            .ToList();
}
