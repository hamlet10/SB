namespace SB.GestionPagos.Application.Contratos.TiposEmpleado;

/// <summary>Catalogo de tipos de empleado disponibles, resuelto desde el contenedor de dependencias.</summary>
public interface IRegistroTiposEmpleado
{
    IReadOnlyList<IDefinicionTipoEmpleado> ObtenerTodas();

    /// <summary>Obtiene la definicion del tipo indicado o lanza una excepcion de validacion si no existe.</summary>
    IDefinicionTipoEmpleado ObtenerPorClave(string claveTipo);

    bool Existe(string claveTipo);
}
