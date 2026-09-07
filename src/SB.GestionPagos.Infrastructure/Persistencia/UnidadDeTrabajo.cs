using SB.GestionPagos.Application.Contratos.Repositorios;

namespace SB.GestionPagos.Infrastructure.Persistencia;

/// <summary>
/// Unidad de trabajo respaldada por el seguimiento de cambios de Entity Framework Core:
/// los repositorios acumulan operaciones y aqui se confirman en una sola transaccion.
/// </summary>
public class UnidadDeTrabajo : IUnidadDeTrabajo
{
    private readonly ContextoBaseDatos contexto;

    public UnidadDeTrabajo(ContextoBaseDatos contexto)
    {
        this.contexto = contexto;
    }

    public Task<int> GuardarCambiosAsync(CancellationToken cancelacion = default) =>
        contexto.SaveChangesAsync(cancelacion);
}
