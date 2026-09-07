namespace SB.GestionPagos.Application.Excepciones;

public class ExcepcionRecursoNoEncontrado : Exception
{
    public ExcepcionRecursoNoEncontrado(string recurso, object identificador)
        : base($"No se encontro {recurso} con identificador '{identificador}'.")
    {
    }

    public ExcepcionRecursoNoEncontrado(string mensaje) : base(mensaje)
    {
    }
}
