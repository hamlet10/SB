namespace SB.GestionPagos.Application.Excepciones;

public class ExcepcionAutenticacion : Exception
{
    public ExcepcionAutenticacion(string mensaje) : base(mensaje)
    {
    }
}
