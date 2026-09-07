using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SB.GestionPagos.Application.Contratos.Servicios;
using SB.GestionPagos.Application.Dtos.TiposEmpleado;

namespace SB.GestionPagos.Api.Controllers;

/// <summary>
/// Publica el catalogo de tipos de empleado con los campos que cada uno requiere.
/// La interfaz construye sus formularios a partir de esta respuesta, por lo que un
/// tipo nuevo queda disponible en pantalla sin modificar el frontend (RNF-02).
/// </summary>
[Authorize]
[Route("api/tipos-empleado")]
public class TiposEmpleadoController : ControladorBase
{
    private readonly IServicioTiposEmpleado servicioTiposEmpleado;

    public TiposEmpleadoController(IServicioTiposEmpleado servicioTiposEmpleado)
    {
        this.servicioTiposEmpleado = servicioTiposEmpleado;
    }

    /// <summary>Devuelve los tipos de empleado disponibles y sus campos de captura.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<DefinicionTipoEmpleadoDto>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<DefinicionTipoEmpleadoDto>> ListarTipos() =>
        Ok(servicioTiposEmpleado.ListarTipos());
}
