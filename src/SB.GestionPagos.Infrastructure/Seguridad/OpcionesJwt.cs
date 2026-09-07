namespace SB.GestionPagos.Infrastructure.Seguridad;

/// <summary>
/// Parametros de emision y validacion del token JWT, leidos de AppSettings.json.
/// </summary>
public class OpcionesJwt
{
    public const string NOMBRE_SECCION = "Jwt";

    public string Emisor { get; set; } = string.Empty;

    public string Audiencia { get; set; } = string.Empty;

    /// <summary>Clave simetrica de firma. En produccion debe provenir de un almacen de secretos.</summary>
    public string ClaveSecreta { get; set; } = string.Empty;

    public int MinutosDeVigencia { get; set; } = 60;
}
