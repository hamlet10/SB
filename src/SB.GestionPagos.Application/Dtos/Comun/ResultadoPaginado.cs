namespace SB.GestionPagos.Application.Dtos.Comun;

public class ResultadoPaginado<TElemento>
{
    public ResultadoPaginado()
    {
        Elementos = new List<TElemento>();
    }

    public ResultadoPaginado(IReadOnlyList<TElemento> elementos, int totalRegistros, int numeroPagina, int tamanoPagina)
    {
        Elementos = elementos;
        TotalRegistros = totalRegistros;
        NumeroPagina = numeroPagina;
        TamanoPagina = tamanoPagina;
    }

    public IReadOnlyList<TElemento> Elementos { get; set; }

    public int TotalRegistros { get; set; }

    public int NumeroPagina { get; set; }

    public int TamanoPagina { get; set; }

    public int TotalPaginas => TamanoPagina <= 0 ? 0 : (int)Math.Ceiling(TotalRegistros / (double)TamanoPagina);
}
