using System.ComponentModel.DataAnnotations;
using SB.GestionPagos.Domain.Comun;
using SB.GestionPagos.Domain.Enumeraciones;

namespace SB.GestionPagos.Application.Dtos.Empleados;

/// <summary>
/// Datos de entrada para crear o actualizar un empleado.
/// Los campos propios de cada tipo viajan en <see cref="ValoresEspecificos"/>, cuyas
/// claves publica el endpoint de tipos de empleado. De esta forma agregar un tipo
/// nuevo no obliga a modificar este contrato (RNF-02).
/// </summary>
public class SolicitudEmpleadoDto
{
    [Required(ErrorMessage = "El tipo de empleado es obligatorio.")]
    public string ClaveTipo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El primer nombre es obligatorio.")]
    [StringLength(ConstantesEmpleado.LONGITUD_MAXIMA_NOMBRE, MinimumLength = 2,
        ErrorMessage = "El primer nombre debe tener entre 2 y 100 caracteres.")]
    public string PrimerNombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El apellido paterno es obligatorio.")]
    [StringLength(ConstantesEmpleado.LONGITUD_MAXIMA_APELLIDO, MinimumLength = 2,
        ErrorMessage = "El apellido paterno debe tener entre 2 y 100 caracteres.")]
    public string ApellidoPaterno { get; set; } = string.Empty;

    [Required(ErrorMessage = "El numero de seguro social es obligatorio.")]
    [StringLength(ConstantesEmpleado.LONGITUD_MAXIMA_NUMERO_SEGURO_SOCIAL, MinimumLength = 5,
        ErrorMessage = "El numero de seguro social debe tener entre 5 y 20 caracteres.")]
    public string NumeroSeguroSocial { get; set; } = string.Empty;

    [Required(ErrorMessage = "El departamento es obligatorio.")]
    [StringLength(ConstantesEmpleado.LONGITUD_MAXIMA_DEPARTAMENTO, MinimumLength = 2,
        ErrorMessage = "El departamento debe tener entre 2 y 100 caracteres.")]
    public string Departamento { get; set; } = string.Empty;

    public EstadoEmpleado Estado { get; set; } = EstadoEmpleado.Activo;

    public Dictionary<string, decimal> ValoresEspecificos { get; set; } = new Dictionary<string, decimal>();
}
