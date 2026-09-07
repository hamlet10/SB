namespace SB.GestionPagos.Application.Contratos.TiposEmpleado;

public interface IRegistroTiposEmpleado
{
    IReadOnlyList<IDefinicionTipoEmpleado> ObtenerTodas();

    IDefinicionTipoEmpleado ObtenerPorClave(string claveTipo);

    bool Existe(string claveTipo);
}
