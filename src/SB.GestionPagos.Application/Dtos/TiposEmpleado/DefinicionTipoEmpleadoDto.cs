namespace SB.GestionPagos.Application.Dtos.TiposEmpleado;

/// <summary>Metadatos publicos de un tipo de empleado registrado en el sistema.</summary>
public class DefinicionTipoEmpleadoDto
{
    public DefinicionTipoEmpleadoDto(
        string claveTipo,
        string nombre,
        string descripcionFormula,
        IReadOnlyList<CampoTipoEmpleadoDto> campos)
    {
        ClaveTipo = claveTipo;
        Nombre = nombre;
        DescripcionFormula = descripcionFormula;
        Campos = campos;
    }

    public string ClaveTipo { get; }

    public string Nombre { get; }

    /// <summary>Formula de calculo en texto, mostrada al usuario como ayuda.</summary>
    public string DescripcionFormula { get; }

    public IReadOnlyList<CampoTipoEmpleadoDto> Campos { get; }
}
