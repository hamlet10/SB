using SB.GestionPagos.Application.Contratos.Seguridad;

namespace SB.GestionPagos.Infrastructure.Comun;

/// <summary>
/// Implementacion del reloj basada en el sistema operativo. En pruebas se sustituye
/// por un doble que devuelve una fecha fija (RNF-05).
/// </summary>
public class ProveedorFechaHoraSistema : IProveedorFechaHora
{
    public DateTime AhoraUtc => DateTime.UtcNow;
}
