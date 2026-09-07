using SB.GestionPagos.Application.Dtos.Autenticacion;
using SB.GestionPagos.Domain.Entidades;

namespace SB.GestionPagos.Services.Mapeadores;

public static class MapeadorUsuarios
{
    public static UsuarioDto ConvertirADto(Usuario usuario) => new UsuarioDto
    {
        Id = usuario.Id,
        NombreUsuario = usuario.NombreUsuario,
        NombreCompleto = usuario.NombreCompleto,
        CorreoElectronico = usuario.CorreoElectronico,
        Rol = usuario.Rol,
        EstaActivo = usuario.EstaActivo,
        FechaCreacion = usuario.FechaCreacion,
        FechaUltimoAcceso = usuario.FechaUltimoAcceso
    };
}
