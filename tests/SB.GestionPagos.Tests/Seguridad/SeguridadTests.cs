using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using SB.GestionPagos.Application.Comun;
using SB.GestionPagos.Application.Dtos.Autenticacion;
using SB.GestionPagos.Application.Excepciones;
using SB.GestionPagos.Domain.Entidades;
using SB.GestionPagos.Domain.Enumeraciones;
using SB.GestionPagos.Infrastructure.Persistencia;
using SB.GestionPagos.Infrastructure.Persistencia.Repositorios;
using SB.GestionPagos.Infrastructure.Seguridad;
using SB.GestionPagos.Services.Autenticacion;
using SB.GestionPagos.Tests.Comun;
using Xunit;

namespace SB.GestionPagos.Tests.Seguridad;

/// <summary>
/// Pruebas del modulo de seguridad: derivacion de contrasenas, emision del token
/// y rechazo de credenciales invalidas (RF-05, RNF-06).
/// </summary>
public class SeguridadTests : IDisposable
{
    private const string NOMBRE_USUARIO_PRUEBA = "administrador";
    private const string CONTRASENA_PRUEBA = "Admin*2025";

    private readonly ContextoDePrueba contextoDePrueba = new ContextoDePrueba();
    private readonly ServicioContrasenas servicioContrasenas = new ServicioContrasenas();

    [Fact]
    public void GenerarHash_NoAlmacenaLaContrasenaEnClaroYUsaUnaSalDistintaPorUsuario()
    {
        (string primerHash, string primeraSal) = servicioContrasenas.GenerarHash(CONTRASENA_PRUEBA);
        (string segundoHash, string segundaSal) = servicioContrasenas.GenerarHash(CONTRASENA_PRUEBA);

        Assert.NotEqual(CONTRASENA_PRUEBA, primerHash);
        Assert.NotEqual(primeraSal, segundaSal);
        Assert.NotEqual(primerHash, segundoHash);
    }

    [Fact]
    public void VerificarContrasena_AceptaLaCorrectaYRechazaLaIncorrecta()
    {
        (string hash, string sal) = servicioContrasenas.GenerarHash(CONTRASENA_PRUEBA);

        Assert.True(servicioContrasenas.VerificarContrasena(CONTRASENA_PRUEBA, hash, sal));
        Assert.False(servicioContrasenas.VerificarContrasena("otra-contrasena", hash, sal));
    }

    [Fact]
    public async Task IniciarSesionAsync_ConCredencialesValidas_EmiteUnTokenConElRolDelUsuario()
    {
        await SembrarUsuarioAsync(RolUsuario.Administrador);
        ServicioAutenticacion servicio = ConstruirServicio();

        RespuestaInicioSesionDto respuesta = await servicio.IniciarSesionAsync(new SolicitudInicioSesionDto
        {
            NombreUsuario = NOMBRE_USUARIO_PRUEBA,
            Contrasena = CONTRASENA_PRUEBA
        });

        JwtSecurityToken token = new JwtSecurityTokenHandler().ReadJwtToken(respuesta.Token);

        Assert.Equal(RolUsuario.Administrador, respuesta.Usuario.Rol);
        Assert.Equal(
            ConstantesSeguridad.ROL_ADMINISTRADOR,
            token.Claims.First(declaracion => declaracion.Type == ClaimTypes.Role).Value);
        Assert.True(respuesta.FechaExpiracion > ProveedorFechaHoraFijo.FECHA_FIJA);
    }

    [Fact]
    public async Task IniciarSesionAsync_ConContrasenaIncorrecta_LanzaExcepcionDeAutenticacion()
    {
        await SembrarUsuarioAsync(RolUsuario.Administrador);
        ServicioAutenticacion servicio = ConstruirServicio();

        await Assert.ThrowsAsync<ExcepcionAutenticacion>(() => servicio.IniciarSesionAsync(
            new SolicitudInicioSesionDto
            {
                NombreUsuario = NOMBRE_USUARIO_PRUEBA,
                Contrasena = "contrasena-incorrecta"
            }));
    }

    [Fact]
    public async Task IniciarSesionAsync_ConUsuarioInactivo_LanzaExcepcionDeAutenticacion()
    {
        await SembrarUsuarioAsync(RolUsuario.Usuario, estaActivo: false);
        ServicioAutenticacion servicio = ConstruirServicio();

        await Assert.ThrowsAsync<ExcepcionAutenticacion>(() => servicio.IniciarSesionAsync(
            new SolicitudInicioSesionDto
            {
                NombreUsuario = NOMBRE_USUARIO_PRUEBA,
                Contrasena = CONTRASENA_PRUEBA
            }));
    }

    public void Dispose() => contextoDePrueba.Dispose();

    private ServicioAutenticacion ConstruirServicio()
    {
        var opcionesJwt = Options.Create(new OpcionesJwt
        {
            Emisor = "SB.GestionPagos.Api",
            Audiencia = "SB.GestionPagos.Web",
            ClaveSecreta = "clave-de-firma-exclusiva-para-las-pruebas-automatizadas",
            MinutosDeVigencia = 60
        });

        return new ServicioAutenticacion(
            new RepositorioUsuarios(contextoDePrueba.Contexto),
            new UnidadDeTrabajo(contextoDePrueba.Contexto),
            servicioContrasenas,
            new GeneradorTokensJwt(opcionesJwt, contextoDePrueba.ProveedorFechaHora),
            contextoDePrueba.ProveedorFechaHora,
            ContextoDePrueba.CrearRegistrador<ServicioAutenticacion>());
    }

    private async Task SembrarUsuarioAsync(RolUsuario rol, bool estaActivo = true)
    {
        (string hash, string sal) = servicioContrasenas.GenerarHash(CONTRASENA_PRUEBA);

        contextoDePrueba.Contexto.Usuarios.Add(new Usuario
        {
            NombreUsuario = NOMBRE_USUARIO_PRUEBA,
            NombreCompleto = "Administrador del Sistema",
            CorreoElectronico = "administrador@sb.gob.do",
            HashContrasena = hash,
            SalContrasena = sal,
            Rol = rol,
            EstaActivo = estaActivo
        });

        await contextoDePrueba.Contexto.SaveChangesAsync();
    }
}
