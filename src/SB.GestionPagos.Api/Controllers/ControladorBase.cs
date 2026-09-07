using Microsoft.AspNetCore.Mvc;

namespace SB.GestionPagos.Api.Controllers;

/// <summary>
/// Base comun de los controladores de la API: fija la ruta, el modo de enlace
/// de modelos y los tipos de respuesta de error compartidos.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public abstract class ControladorBase : ControllerBase
{
}
