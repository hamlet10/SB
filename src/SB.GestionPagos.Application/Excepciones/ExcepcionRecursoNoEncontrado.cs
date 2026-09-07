namespace SB.GestionPagos.Application.Excepciones;

/// <summary>Se lanza cuando el recurso solicitado no existe. Se traduce a HTTP 404.</summary>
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
