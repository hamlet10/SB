using SB.GestionPagos.Application.Contratos.TiposEmpleado;
using SB.GestionPagos.Application.Excepciones;

namespace SB.GestionPagos.Services.TiposEmpleado;

/// <summary>
/// Catalogo de tipos de empleado construido a partir de todas las definiciones
/// registradas en el contenedor de dependencias. Agregar un tipo nuevo no requiere
/// modificar esta clase.
/// </summary>
public class RegistroTiposEmpleado : IRegistroTiposEmpleado
{
    private readonly IReadOnlyDictionary<string, IDefinicionTipoEmpleado> definicionesPorClave;
    private readonly IReadOnlyList<IDefinicionTipoEmpleado> definiciones;

    public RegistroTiposEmpleado(IEnumerable<IDefinicionTipoEmpleado> definiciones)
    {
        this.definiciones = definiciones.OrderBy(definicion => definicion.Nombre, StringComparer.Ordinal).ToList();
        definicionesPorClave = this.definiciones.ToDictionary(
            definicion => definicion.ClaveTipo,
            StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyList<IDefinicionTipoEmpleado> ObtenerTodas() => definiciones;

    public IDefinicionTipoEmpleado ObtenerPorClave(string claveTipo)
    {
        if (string.IsNullOrWhiteSpace(claveTipo) ||
            !definicionesPorClave.TryGetValue(claveTipo, out IDefinicionTipoEmpleado? definicion))
        {
            string tiposValidos = string.Join(", ", definicionesPorClave.Keys);
            throw new ExcepcionValidacion(
                $"El tipo de empleado indicado no existe. Tipos validos: {tiposValidos}.");
        }

        return definicion;
    }

    public bool Existe(string claveTipo) =>
        !string.IsNullOrWhiteSpace(claveTipo) && definicionesPorClave.ContainsKey(claveTipo);
}
