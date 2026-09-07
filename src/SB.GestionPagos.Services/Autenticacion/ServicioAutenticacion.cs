using Microsoft.Extensions.Logging;
using SB.GestionPagos.Application.Contratos.Repositorios;
using SB.GestionPagos.Application.Contratos.Seguridad;
using SB.GestionPagos.Application.Contratos.Servicios;
using SB.GestionPagos.Application.Dtos.Autenticacion;
using SB.GestionPagos.Application.Excepciones;
using SB.GestionPagos.Domain.Entidades;
using SB.GestionPagos.Services.Mapeadores;

namespace SB.GestionPagos.Services.Autenticacion;

/// <summary>Valida credenciales y emite el token JWT de acceso (RF-05).</summary>
public class ServicioAutenticacion : IServicioAutenticacion
{
    private const string MENSAJE_CREDENCIALES_INVALIDAS = "El nombre de usuario o la contrasena no son correctos.";

    private readonly IRepositorioUsuarios repositorioUsuarios;
    private readonly IUnidadDeTrabajo unidadDeTrabajo;
    private readonly IServicioContrasenas servicioContrasenas;
    private readonly IGeneradorTokens generadorTokens;
    private readonly IProveedorFechaHora proveedorFechaHora;
    private readonly ILogger<ServicioAutenticacion> registrador;

    public ServicioAutenticacion(
        IRepositorioUsuarios repositorioUsuarios,
        IUnidadDeTrabajo unidadDeTrabajo,
        IServicioContrasenas servicioContrasenas,
        IGeneradorTokens generadorTokens,
        IProveedorFechaHora proveedorFechaHora,
        ILogger<ServicioAutenticacion> registrador)
    {
        this.repositorioUsuarios = repositorioUsuarios;
        this.unidadDeTrabajo = unidadDeTrabajo;
        this.servicioContrasenas = servicioContrasenas;
        this.generadorTokens = generadorTokens;
        this.proveedorFechaHora = proveedorFechaHora;
        this.registrador = registrador;
    }

    public async Task<RespuestaInicioSesionDto> IniciarSesionAsync(
        SolicitudInicioSesionDto solicitud,
        CancellationToken cancelacion = default)
    {
        Usuario? usuario = await repositorioUsuarios.ObtenerPorNombreUsuarioAsync(solicitud.NombreUsuario, cancelacion);

        if (usuario is null || !usuario.EstaActivo)
        {
            registrador.LogWarning(
                "Intento de inicio de sesion fallido para el usuario {NombreUsuario}: usuario inexistente o inactivo.",
                solicitud.NombreUsuario);
            throw new ExcepcionAutenticacion(MENSAJE_CREDENCIALES_INVALIDAS);
        }

        bool contrasenaValida = servicioContrasenas.VerificarContrasena(
            solicitud.Contrasena,
            usuario.HashContrasena,
            usuario.SalContrasena);

        if (!contrasenaValida)
        {
            registrador.LogWarning(
                "Intento de inicio de sesion fallido para el usuario {NombreUsuario}: contrasena incorrecta.",
                solicitud.NombreUsuario);
            throw new ExcepcionAutenticacion(MENSAJE_CREDENCIALES_INVALIDAS);
        }

        usuario.FechaUltimoAcceso = proveedorFechaHora.AhoraUtc;
        repositorioUsuarios.Actualizar(usuario);
        await unidadDeTrabajo.GuardarCambiosAsync(cancelacion);

        (string token, DateTime fechaExpiracion) = generadorTokens.GenerarToken(usuario);

        registrador.LogInformation(
            "Inicio de sesion exitoso. Usuario={NombreUsuario} Rol={Rol}",
            usuario.NombreUsuario,
            usuario.Rol);

        return new RespuestaInicioSesionDto
        {
            Token = token,
            FechaExpiracion = fechaExpiracion,
            Usuario = MapeadorUsuarios.ConvertirADto(usuario)
        };
    }
}
