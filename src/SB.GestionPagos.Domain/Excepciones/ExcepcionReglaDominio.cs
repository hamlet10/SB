namespace SB.GestionPagos.Domain.Excepciones;

public class ExcepcionReglaDominio : Exception
{
    public ExcepcionReglaDominio(string mensaje) : base(mensaje)
    {
    }
}
