namespace SB.GestionPagos.Application.Dtos.TiposEmpleado;

public class CampoTipoEmpleadoDto
{
    public CampoTipoEmpleadoDto(
        string clave,
        string etiqueta,
        ClaseCampo clase,
        decimal valorMinimo,
        decimal? valorMaximo,
        string ayuda)
    {
        Clave = clave;
        Etiqueta = etiqueta;
        Clase = clase;
        ValorMinimo = valorMinimo;
        ValorMaximo = valorMaximo;
        Ayuda = ayuda;
    }

    public string Clave { get; }

    public string Etiqueta { get; }

    public ClaseCampo Clase { get; }

    public decimal ValorMinimo { get; }

    public decimal? ValorMaximo { get; }

    public string Ayuda { get; }
}
