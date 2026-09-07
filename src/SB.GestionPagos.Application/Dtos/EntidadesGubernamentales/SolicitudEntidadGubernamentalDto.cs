using System.ComponentModel.DataAnnotations;

namespace SB.GestionPagos.Application.Dtos.EntidadesGubernamentales;

public class SolicitudEntidadGubernamentalDto
{
    [Required(ErrorMessage = "El nombre de la entidad es obligatorio.")]
    [StringLength(250, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 250 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La categoria es obligatoria.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "La categoria debe tener entre 3 y 150 caracteres.")]
    public string Categoria { get; set; } = string.Empty;

    [Required(ErrorMessage = "El poder del estado es obligatorio.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "El poder del estado debe tener entre 3 y 150 caracteres.")]
    public string PoderDelEstado { get; set; } = string.Empty;

    [Required(ErrorMessage = "El sector es obligatorio.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "El sector debe tener entre 2 y 150 caracteres.")]
    public string Sector { get; set; } = string.Empty;
}
