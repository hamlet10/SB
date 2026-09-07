using SB.GestionPagos.Domain.Comun;
using SB.GestionPagos.Domain.Enumeraciones;
using SB.GestionPagos.Domain.Excepciones;
using SB.GestionPagos.Domain.ObjetosValor;

namespace SB.GestionPagos.Domain.Entidades;

public abstract class Empleado
{
    private string primerNombre = string.Empty;
    private string apellidoPaterno = string.Empty;
    private string numeroSeguroSocial = string.Empty;
    private string departamento = string.Empty;

    public int Id { get; protected set; }

    public string PrimerNombre
    {
        get => primerNombre;
        set => primerNombre = ValidarTextoRequerido(value, nameof(PrimerNombre), ConstantesEmpleado.LONGITUD_MAXIMA_NOMBRE);
    }

    public string ApellidoPaterno
    {
        get => apellidoPaterno;
        set => apellidoPaterno = ValidarTextoRequerido(value, nameof(ApellidoPaterno), ConstantesEmpleado.LONGITUD_MAXIMA_APELLIDO);
    }

    public string NumeroSeguroSocial
    {
        get => numeroSeguroSocial;
        set => numeroSeguroSocial = ValidarTextoRequerido(value, nameof(NumeroSeguroSocial), ConstantesEmpleado.LONGITUD_MAXIMA_NUMERO_SEGURO_SOCIAL);
    }

    public string Departamento
    {
        get => departamento;
        set => departamento = ValidarTextoRequerido(value, nameof(Departamento), ConstantesEmpleado.LONGITUD_MAXIMA_DEPARTAMENTO);
    }

    public EstadoEmpleado Estado { get; set; } = EstadoEmpleado.Activo;

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;

    public abstract string ClaveTipo { get; }

    public abstract string NombreTipo { get; }

    public abstract DetallePagoSemanal CalcularPagoSemanal();

    public string ObtenerNombreCompleto() => $"{PrimerNombre} {ApellidoPaterno}".Trim();

    protected static decimal ValidarMontoNoNegativo(decimal valor, string nombrePropiedad)
    {
        if (valor < ConstantesEmpleado.MONTO_MINIMO_PERMITIDO)
        {
            throw new ExcepcionReglaDominio($"El campo {nombrePropiedad} no puede ser negativo.");
        }

        return valor;
    }

    private static string ValidarTextoRequerido(string valor, string nombrePropiedad, int longitudMaxima)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new ExcepcionReglaDominio($"El campo {nombrePropiedad} es obligatorio.");
        }

        string valorNormalizado = valor.Trim();
        if (valorNormalizado.Length > longitudMaxima)
        {
            throw new ExcepcionReglaDominio($"El campo {nombrePropiedad} no puede exceder {longitudMaxima} caracteres.");
        }

        return valorNormalizado;
    }
}
