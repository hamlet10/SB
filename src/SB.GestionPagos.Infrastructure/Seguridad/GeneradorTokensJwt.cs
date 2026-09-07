using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SB.GestionPagos.Application.Comun;
using SB.GestionPagos.Application.Contratos.Seguridad;
using SB.GestionPagos.Domain.Entidades;

namespace SB.GestionPagos.Infrastructure.Seguridad;

public class GeneradorTokensJwt : IGeneradorTokens
{
    private readonly OpcionesJwt opcionesJwt;
    private readonly IProveedorFechaHora proveedorFechaHora;

    public GeneradorTokensJwt(IOptions<OpcionesJwt> opcionesJwt, IProveedorFechaHora proveedorFechaHora)
    {
        this.opcionesJwt = opcionesJwt.Value;
        this.proveedorFechaHora = proveedorFechaHora;
    }

    public (string Token, DateTime FechaExpiracion) GenerarToken(Usuario usuario)
    {
        DateTime fechaEmision = proveedorFechaHora.AhoraUtc;
        DateTime fechaExpiracion = fechaEmision.AddMinutes(opcionesJwt.MinutosDeVigencia);

        var credenciales = new SigningCredentials(
            ObtenerClaveDeFirma(opcionesJwt.ClaveSecreta),
            SecurityAlgorithms.HmacSha256);

        var declaraciones = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new Claim(ConstantesSeguridad.CLAIM_IDENTIFICADOR_USUARIO, usuario.Id.ToString()),
            new Claim(ConstantesSeguridad.CLAIM_NOMBRE_USUARIO, usuario.NombreUsuario),
            new Claim(ConstantesSeguridad.CLAIM_NOMBRE_COMPLETO, usuario.NombreCompleto),
            new Claim(ClaimTypes.Name, usuario.NombreUsuario),
            new Claim(ClaimTypes.Role, usuario.Rol.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: opcionesJwt.Emisor,
            audience: opcionesJwt.Audiencia,
            claims: declaraciones,
            notBefore: fechaEmision,
            expires: fechaExpiracion,
            signingCredentials: credenciales);

        return (new JwtSecurityTokenHandler().WriteToken(token), fechaExpiracion);
    }

    public static SymmetricSecurityKey ObtenerClaveDeFirma(string claveSecreta) =>
        new SymmetricSecurityKey(Encoding.UTF8.GetBytes(claveSecreta));
}
