using Microsoft.AspNetCore.Mvc;

namespace SB.GestionPagos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public abstract class ControladorBase : ControllerBase
{
}
