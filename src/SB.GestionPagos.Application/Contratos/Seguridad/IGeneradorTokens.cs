using SB.GestionPagos.Domain.Entidades;

namespace SB.GestionPagos.Application.Contratos.Seguridad;

public interface IGeneradorTokens
{
    (string Token, DateTime FechaExpiracion) GenerarToken(Usuario usuario);
}
