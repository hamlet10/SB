namespace SB.GestionPagos.Domain.Entidades;

/// <summary>
/// Entidad gubernamental de la Republica Dominicana (RF-07).
/// Su almacenamiento es un archivo de texto plano dentro del propio proyecto,
/// segun exigen las especificaciones tecnicas de la API.
/// </summary>
public class EntidadGubernamental
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Categoria { get; set; } = string.Empty;

    public string PoderDelEstado { get; set; } = string.Empty;

    public string Sector { get; set; } = string.Empty;
}
