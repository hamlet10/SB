namespace SB.GestionPagos.Application.Dtos.EntidadesGubernamentales;

public class EntidadGubernamentalDto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Categoria { get; set; } = string.Empty;

    public string PoderDelEstado { get; set; } = string.Empty;

    public string Sector { get; set; } = string.Empty;
}
