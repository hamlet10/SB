using SB.GestionPagos.Application.Contratos.Seguridad;

namespace SB.GestionPagos.Infrastructure.Comun;

public class ProveedorFechaHoraSistema : IProveedorFechaHora
{
    public DateTime AhoraUtc => DateTime.UtcNow;
}
