using SB.GestionPagos.Domain.Comun;
using SB.GestionPagos.Domain.Enumeraciones;
using SB.GestionPagos.Domain.Excepciones;
using SB.GestionPagos.Domain.ObjetosValor;

namespace SB.GestionPagos.Domain.Entidades;

/// <summary>
/// Raiz de la jerarquia de empleados.
/// <para>
/// El calculo del pago semanal es un metodo abstracto: cada tipo de empleado lo
/// resuelve por polimorfismo. Agregar un quinto tipo de empleado consiste en crear
/// una clase derivada nueva; ninguna clase existente se modifica (principio
/// Abierto/Cerrado, RNF-02).
/// </para>
/// <para>
/// Los campos comunes primerNombre y apellidoPaterno viven en la clase base:
/// el documento omite primerNombre en "Empleado por Horas" y se trata como
/// omision tipografica (decision D-03 documentada en el README).
/// </para>
/// </summary>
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

    /// <summary>
    /// Campo comun agregado para soportar el filtro por departamento (RF-04).
    /// El documento no lo lista en la captura; decision D-02 del README.
    /// </summary>
    public string Departamento
    {
        get => departamento;
        set => departamento = ValidarTextoRequerido(value, nameof(Departamento), ConstantesEmpleado.LONGITUD_MAXIMA_DEPARTAMENTO);
    }

    /// <summary>Campo comun agregado para soportar el filtro por estado (RF-04, decision D-02).</summary>
    public EstadoEmpleado Estado { get; set; } = EstadoEmpleado.Activo;

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Clave estable que identifica el tipo de empleado. Se usa como discriminador
    /// de la tabla en base de datos y como contrato con el frontend.
    /// </summary>
    public abstract string ClaveTipo { get; }

    /// <summary>Nombre del tipo mostrado al usuario final.</summary>
    public abstract string NombreTipo { get; }

    /// <summary>
    /// Calcula el pago correspondiente a la semana devolviendo el total y su desglose.
    /// Cada tipo de empleado implementa su propia formula (RF-03).
    /// </summary>
    public abstract DetallePagoSemanal CalcularPagoSemanal();

    /// <summary>Nombre completo del empleado, util para listados y reportes.</summary>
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
