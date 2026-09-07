using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using SB.GestionPagos.Infrastructure.Seguridad;

namespace SB.GestionPagos.Api.Configuracion;

/// <summary>
/// Configuracion de la autenticacion por token portador: valida firma, emisor,
/// audiencia y vigencia del token en cada solicitud (RNF-06).
/// </summary>
public static class ConfiguracionAutenticacion
{
    public static IServiceCollection AgregarAutenticacionPorToken(
        this IServiceCollection servicios,
        IConfiguration configuracion)
    {
        var opcionesJwt = new OpcionesJwt();
        configuracion.GetSection(OpcionesJwt.NOMBRE_SECCION).Bind(opcionesJwt);

        if (string.IsNullOrWhiteSpace(opcionesJwt.ClaveSecreta))
        {
            throw new InvalidOperationException(
                "No se configuro la clave secreta del token JWT en AppSettings.json.");
        }

        servicios
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opciones =>
            {
                opciones.RequireHttpsMetadata = false;
                opciones.SaveToken = true;
                opciones.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = opcionesJwt.Emisor,
                    ValidAudience = opcionesJwt.Audiencia,
                    IssuerSigningKey = GeneradorTokensJwt.ObtenerClaveDeFirma(opcionesJwt.ClaveSecreta),
                    ClockSkew = TimeSpan.Zero
                };
            });

        servicios.AddAuthorization();

        return servicios;
    }
}
