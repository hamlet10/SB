using System.ComponentModel.DataAnnotations;
using SB.GestionPagos.Domain.Enumeraciones;

namespace SB.GestionPagos.Application.Dtos.Autenticacion;

public class SolicitudUsuarioDto
{
    [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
    [StringLength(50, MinimumLength = 4, ErrorMessage = "El nombre de usuario debe tener entre 4 y 50 caracteres.")]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "El nombre completo debe tener entre 3 y 150 caracteres.")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo electronico es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo electronico no tiene un formato valido.")]
    public string CorreoElectronico { get; set; } = string.Empty;

    /// <summary>Obligatoria al crear el usuario; opcional al actualizarlo.</summary>
    [StringLength(100, MinimumLength = 8, ErrorMessage = "La contrasena debe tener al menos 8 caracteres.")]
    public string? Contrasena { get; set; }

    public RolUsuario Rol { get; set; } = RolUsuario.Usuario;

    public bool EstaActivo { get; set; } = true;
}
