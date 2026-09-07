namespace SB.GestionPagos.Application.Excepciones;

/// <summary>Se lanza ante credenciales invalidas o usuario deshabilitado. Se traduce a HTTP 401.</summary>
public class ExcepcionAutenticacion : Exception
{
    public ExcepcionAutenticacion(string mensaje) : base(mensaje)
    {
    }
}
