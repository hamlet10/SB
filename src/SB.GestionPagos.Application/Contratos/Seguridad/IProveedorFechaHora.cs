namespace SB.GestionPagos.Application.Contratos.Seguridad;

/// <summary>
/// Abstraccion del reloj del sistema. Elimina la dependencia estatica de DateTime.UtcNow
/// y permite pruebas deterministas del reporte semanal (RNF-05).
/// </summary>
public interface IProveedorFechaHora
{
    DateTime AhoraUtc { get; }
}
