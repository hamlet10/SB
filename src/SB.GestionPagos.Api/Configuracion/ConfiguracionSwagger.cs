using Microsoft.OpenApi.Models;

namespace SB.GestionPagos.Api.Configuracion;

/// <summary>
/// Documentacion de la API con Swagger, habilitando la autorizacion por token
/// portador desde la propia interfaz de Swagger (RF-10).
/// </summary>
public static class ConfiguracionSwagger
{
    private const string NOMBRE_ESQUEMA_SEGURIDAD = "Bearer";
    private const string VERSION_DOCUMENTO = "v1";
    private const string TITULO_DOCUMENTO = "SB - Sistema de Gestion de Pagos de Empleados";

    private const string DESCRIPCION_DOCUMENTO =
        "API REST para el calculo de pagos semanales, la administracion de empleados y usuarios, " +
        "la generacion de reportes y el mantenimiento de entidades gubernamentales de la Republica Dominicana.";

    private const string DESCRIPCION_SEGURIDAD =
        "Autenticacion JWT. Escriba unicamente el token obtenido en /api/autenticacion/iniciar-sesion; " +
        "el prefijo Bearer se agrega automaticamente.";

    public static IServiceCollection AgregarDocumentacionApi(this IServiceCollection servicios)
    {
        servicios.AddEndpointsApiExplorer();

        servicios.AddSwaggerGen(opciones =>
        {
            opciones.SwaggerDoc(VERSION_DOCUMENTO, new OpenApiInfo
            {
                Version = VERSION_DOCUMENTO,
                Title = TITULO_DOCUMENTO,
                Description = DESCRIPCION_DOCUMENTO
            });

            opciones.AddSecurityDefinition(NOMBRE_ESQUEMA_SEGURIDAD, new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = NOMBRE_ESQUEMA_SEGURIDAD.ToLowerInvariant(),
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = DESCRIPCION_SEGURIDAD
            });

            opciones.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = NOMBRE_ESQUEMA_SEGURIDAD
                        }
                    },
                    Array.Empty<string>()
                }
            });

            string rutaComentarios = Path.Combine(
                AppContext.BaseDirectory,
                $"{typeof(ConfiguracionSwagger).Assembly.GetName().Name}.xml");

            if (File.Exists(rutaComentarios))
            {
                opciones.IncludeXmlComments(rutaComentarios);
            }
        });

        return servicios;
    }
}
