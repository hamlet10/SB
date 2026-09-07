namespace SB.GestionPagos.Application.Excepciones;

/// <summary>Se lanza ante un conflicto de estado, por ejemplo un duplicado. Se traduce a HTTP 409.</summary>
public class ExcepcionConflicto : Exception
{
    public ExcepcionConflicto(string mensaje) : base(mensaje)
    {
    }
}
