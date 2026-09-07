using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SB.GestionPagos.Application.Contratos.Servicios;
using SB.GestionPagos.Application.Dtos.TiposEmpleado;

namespace SB.GestionPagos.Api.Controllers;

[Authorize]
[Route("api/tipos-empleado")]
public class TiposEmpleadoController : ControladorBase
{
    private readonly IServicioTiposEmpleado servicioTiposEmpleado;

    public TiposEmpleadoController(IServicioTiposEmpleado servicioTiposEmpleado)
    {
        this.servicioTiposEmpleado = servicioTiposEmpleado;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<DefinicionTipoEmpleadoDto>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<DefinicionTipoEmpleadoDto>> ListarTipos() =>
        Ok(servicioTiposEmpleado.ListarTipos());
}
