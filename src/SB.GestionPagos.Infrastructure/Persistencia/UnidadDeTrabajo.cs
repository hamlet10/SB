using SB.GestionPagos.Application.Contratos.Repositorios;

namespace SB.GestionPagos.Infrastructure.Persistencia;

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
