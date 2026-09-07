namespace SB.GestionPagos.Application.Excepciones;

public class ExcepcionConflicto : Exception
{
    public ExcepcionConflicto(string mensaje) : base(mensaje)
    {
    }
}
