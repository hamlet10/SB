namespace SB.GestionPagos.Application.Dtos.TiposEmpleado;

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

    public string DescripcionFormula { get; }

    public IReadOnlyList<CampoTipoEmpleadoDto> Campos { get; }
}
