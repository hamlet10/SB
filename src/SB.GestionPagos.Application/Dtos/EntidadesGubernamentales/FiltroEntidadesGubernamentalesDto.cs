using SB.GestionPagos.Application.Comun;

namespace SB.GestionPagos.Application.Dtos.EntidadesGubernamentales;

public class FiltroEntidadesGubernamentalesDto
{
    private int numeroPagina = ConstantesPaginacion.NUMERO_PAGINA_INICIAL;
    private int tamanoPagina = ConstantesPaginacion.TAMANO_PAGINA_POR_DEFECTO;

    public string? Nombre { get; set; }

    public string? Categoria { get; set; }

    public string? PoderDelEstado { get; set; }

    public string? Sector { get; set; }

    public int NumeroPagina
    {
        get => numeroPagina;
        set => numeroPagina = value < ConstantesPaginacion.NUMERO_PAGINA_INICIAL
            ? ConstantesPaginacion.NUMERO_PAGINA_INICIAL
            : value;
    }

    public int TamanoPagina
    {
        get => tamanoPagina;
        set => tamanoPagina = value is <= 0 or > ConstantesPaginacion.TAMANO_PAGINA_MAXIMO
            ? ConstantesPaginacion.TAMANO_PAGINA_POR_DEFECTO
            : value;
    }
}
