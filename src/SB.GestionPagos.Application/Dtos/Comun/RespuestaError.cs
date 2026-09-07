namespace SB.GestionPagos.Application.Dtos.Comun;

public class RespuestaError
{
    public int CodigoEstado { get; set; }

    public string Mensaje { get; set; } = string.Empty;

    public string IdentificadorCorrelacion { get; set; } = string.Empty;

    public IDictionary<string, string[]>? Errores { get; set; }
}
