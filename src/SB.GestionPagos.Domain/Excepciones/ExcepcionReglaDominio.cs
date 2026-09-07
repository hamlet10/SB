namespace SB.GestionPagos.Domain.Excepciones;

/// <summary>
/// Se lanza cuando una invariante del dominio es violada.
/// La capa de presentacion la traduce a un HTTP 400.
/// </summary>
public class ExcepcionReglaDominio : Exception
{
    public ExcepcionReglaDominio(string mensaje) : base(mensaje)
    {
    }
}
