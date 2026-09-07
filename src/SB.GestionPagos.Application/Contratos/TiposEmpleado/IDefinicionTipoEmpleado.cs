using SB.GestionPagos.Application.Dtos.TiposEmpleado;
using SB.GestionPagos.Domain.Entidades;

namespace SB.GestionPagos.Application.Contratos.TiposEmpleado;

/// <summary>
/// Contrato que describe y construye un tipo de empleado.
/// <para>
/// Es la pieza que hace efectivo el principio Abierto/Cerrado (RNF-02): registrar un
/// tipo nuevo consiste en agregar una implementacion de esta interfaz y su clase de
/// dominio correspondiente. Ni los servicios, ni los controladores, ni el frontend
/// necesitan cambios, porque todos consumen estos metadatos en tiempo de ejecucion.
/// </para>
/// </summary>
public interface IDefinicionTipoEmpleado
{
    /// <summary>Clave estable del tipo, coincidente con Empleado.ClaveTipo.</summary>
    string ClaveTipo { get; }

    /// <summary>Nombre legible del tipo.</summary>
    string Nombre { get; }

    /// <summary>Explicacion textual de la formula de calculo aplicada.</summary>
    string DescripcionFormula { get; }

    /// <summary>Campos de captura propios del tipo.</summary>
    IReadOnlyList<CampoTipoEmpleadoDto> Campos { get; }

    /// <summary>Crea una instancia vacia de la clase de dominio asociada al tipo.</summary>
    Empleado CrearInstancia();

    /// <summary>Asigna al empleado los valores propios del tipo, validando su presencia.</summary>
    void AsignarValores(Empleado empleado, IReadOnlyDictionary<string, decimal> valores);

    /// <summary>Extrae del empleado los valores propios del tipo para exponerlos en la API.</summary>
    IDictionary<string, decimal> ObtenerValores(Empleado empleado);
}
