using SB.GestionPagos.Application.Dtos.EntidadesGubernamentales;
using SB.GestionPagos.Domain.Entidades;

namespace SB.GestionPagos.Services.Mapeadores;

public static class MapeadorEntidadesGubernamentales
{
    public static EntidadGubernamentalDto ConvertirADto(EntidadGubernamental entidad) => new EntidadGubernamentalDto
    {
        Id = entidad.Id,
        Nombre = entidad.Nombre,
        Categoria = entidad.Categoria,
        PoderDelEstado = entidad.PoderDelEstado,
        Sector = entidad.Sector
    };
}
