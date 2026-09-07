using SB.GestionPagos.Domain.Enumeraciones;

namespace SB.GestionPagos.Application.Dtos.Autenticacion;

public class UsuarioDto
{
    public int Id { get; set; }

    public string NombreUsuario { get; set; } = string.Empty;

    public string NombreCompleto { get; set; } = string.Empty;

    public string CorreoElectronico { get; set; } = string.Empty;

    public RolUsuario Rol { get; set; }

    public bool EstaActivo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaUltimoAcceso { get; set; }
}
