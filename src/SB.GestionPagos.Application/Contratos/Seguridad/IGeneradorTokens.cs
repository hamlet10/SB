using SB.GestionPagos.Domain.Entidades;

namespace SB.GestionPagos.Application.Contratos.Seguridad;

/// <summary>Emision de tokens JWT firmados para el usuario autenticado (RF-05).</summary>
public interface IGeneradorTokens
{
    (string Token, DateTime FechaExpiracion) GenerarToken(Usuario usuario);
}
