namespace SB.GestionPagos.Application.Excepciones;

public class ExcepcionValidacion : Exception
{
    public ExcepcionValidacion(string mensaje) : base(mensaje)
    {
        Errores = new Dictionary<string, string[]>();
    }

    public ExcepcionValidacion(string mensaje, IDictionary<string, string[]> errores) : base(mensaje)
    {
        Errores = errores;
    }

    public IDictionary<string, string[]> Errores { get; }
}
