using SB.GestionPagos.Domain.Enumeraciones;

namespace SB.GestionPagos.Domain.Entidades;

public class Usuario
{
    public int Id { get; set; }

    public string NombreUsuario { get; set; } = string.Empty;

    public string NombreCompleto { get; set; } = string.Empty;

    public string CorreoElectronico { get; set; } = string.Empty;

    public string HashContrasena { get; set; } = string.Empty;

    public string SalContrasena { get; set; } = string.Empty;

    public RolUsuario Rol { get; set; } = RolUsuario.Usuario;

    public bool EstaActivo { get; set; } = true;

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public DateTime? FechaUltimoAcceso { get; set; }
}
