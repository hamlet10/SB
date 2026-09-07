namespace SB.GestionPagos.Application.Dtos.Comun;

/// <summary>Formato uniforme de error devuelto por la API (RF-09).</summary>
public class RespuestaError
{
    public int CodigoEstado { get; set; }

    public string Mensaje { get; set; } = string.Empty;

    public string IdentificadorCorrelacion { get; set; } = string.Empty;

    public IDictionary<string, string[]>? Errores { get; set; }
}
