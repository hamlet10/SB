namespace SB.GestionPagos.Application.Dtos.Autenticacion;

public class RespuestaInicioSesionDto
{
    public string Token { get; set; } = string.Empty;

    public DateTime FechaExpiracion { get; set; }

    public UsuarioDto Usuario { get; set; } = new UsuarioDto();
}
