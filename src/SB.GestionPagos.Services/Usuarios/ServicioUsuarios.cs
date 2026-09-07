using Microsoft.Extensions.Logging;
using SB.GestionPagos.Application.Contratos.Repositorios;
using SB.GestionPagos.Application.Contratos.Seguridad;
using SB.GestionPagos.Application.Contratos.Servicios;
using SB.GestionPagos.Application.Dtos.Autenticacion;
using SB.GestionPagos.Application.Excepciones;
using SB.GestionPagos.Domain.Entidades;
using SB.GestionPagos.Services.Mapeadores;

namespace SB.GestionPagos.Services.Usuarios;

/// <summary>Mantenimiento de usuarios y asignacion de roles (RF-05).</summary>
public class ServicioUsuarios : IServicioUsuarios
{
    private const string NOMBRE_RECURSO = "el usuario";

    private readonly IRepositorioUsuarios repositorioUsuarios;
    private readonly IUnidadDeTrabajo unidadDeTrabajo;
    private readonly IServicioContrasenas servicioContrasenas;
    private readonly IProveedorFechaHora proveedorFechaHora;
    private readonly ILogger<ServicioUsuarios> registrador;

    public ServicioUsuarios(
        IRepositorioUsuarios repositorioUsuarios,
        IUnidadDeTrabajo unidadDeTrabajo,
        IServicioContrasenas servicioContrasenas,
        IProveedorFechaHora proveedorFechaHora,
        ILogger<ServicioUsuarios> registrador)
    {
        this.repositorioUsuarios = repositorioUsuarios;
        this.unidadDeTrabajo = unidadDeTrabajo;
        this.servicioContrasenas = servicioContrasenas;
        this.proveedorFechaHora = proveedorFechaHora;
        this.registrador = registrador;
    }

    public async Task<IReadOnlyList<UsuarioDto>> ListarAsync(CancellationToken cancelacion = default)
    {
        IReadOnlyList<Usuario> usuarios = await repositorioUsuarios.ListarAsync(cancelacion);
        return usuarios.Select(MapeadorUsuarios.ConvertirADto).ToList();
    }

    public async Task<UsuarioDto> ObtenerPorIdAsync(int identificador, CancellationToken cancelacion = default)
    {
        Usuario usuario = await ObtenerUsuarioOFallarAsync(identificador, cancelacion);
        return MapeadorUsuarios.ConvertirADto(usuario);
    }

    public async Task<UsuarioDto> CrearAsync(SolicitudUsuarioDto solicitud, CancellationToken cancelacion = default)
    {
        if (string.IsNullOrWhiteSpace(solicitud.Contrasena))
        {
            throw new ExcepcionValidacion("La contrasena es obligatoria al crear un usuario.");
        }

        await ValidarNombreUsuarioUnicoAsync(solicitud.NombreUsuario, null, cancelacion);

        (string hash, string sal) = servicioContrasenas.GenerarHash(solicitud.Contrasena);

        var usuario = new Usuario
        {
            NombreUsuario = solicitud.NombreUsuario.Trim(),
            NombreCompleto = solicitud.NombreCompleto.Trim(),
            CorreoElectronico = solicitud.CorreoElectronico.Trim(),
            HashContrasena = hash,
            SalContrasena = sal,
            Rol = solicitud.Rol,
            EstaActivo = solicitud.EstaActivo,
            FechaCreacion = proveedorFechaHora.AhoraUtc
        };

        await repositorioUsuarios.AgregarAsync(usuario, cancelacion);
        await unidadDeTrabajo.GuardarCambiosAsync(cancelacion);

        registrador.LogInformation(
            "Usuario creado. Identificador={Identificador} NombreUsuario={NombreUsuario} Rol={Rol}",
            usuario.Id,
            usuario.NombreUsuario,
            usuario.Rol);

        return MapeadorUsuarios.ConvertirADto(usuario);
    }

    public async Task<UsuarioDto> ActualizarAsync(
        int identificador,
        SolicitudUsuarioDto solicitud,
        CancellationToken cancelacion = default)
    {
        Usuario usuario = await ObtenerUsuarioOFallarAsync(identificador, cancelacion);
        await ValidarNombreUsuarioUnicoAsync(solicitud.NombreUsuario, identificador, cancelacion);

        usuario.NombreUsuario = solicitud.NombreUsuario.Trim();
        usuario.NombreCompleto = solicitud.NombreCompleto.Trim();
        usuario.CorreoElectronico = solicitud.CorreoElectronico.Trim();
        usuario.Rol = solicitud.Rol;
        usuario.EstaActivo = solicitud.EstaActivo;

        if (!string.IsNullOrWhiteSpace(solicitud.Contrasena))
        {
            (string hash, string sal) = servicioContrasenas.GenerarHash(solicitud.Contrasena);
            usuario.HashContrasena = hash;
            usuario.SalContrasena = sal;
        }

        repositorioUsuarios.Actualizar(usuario);
        await unidadDeTrabajo.GuardarCambiosAsync(cancelacion);

        registrador.LogInformation("Usuario actualizado. Identificador={Identificador}", usuario.Id);

        return MapeadorUsuarios.ConvertirADto(usuario);
    }

    public async Task EliminarAsync(int identificador, CancellationToken cancelacion = default)
    {
        Usuario usuario = await ObtenerUsuarioOFallarAsync(identificador, cancelacion);

        repositorioUsuarios.Eliminar(usuario);
        await unidadDeTrabajo.GuardarCambiosAsync(cancelacion);

        registrador.LogWarning("Usuario eliminado. Identificador={Identificador}", identificador);
    }

    private async Task<Usuario> ObtenerUsuarioOFallarAsync(int identificador, CancellationToken cancelacion)
    {
        Usuario? usuario = await repositorioUsuarios.ObtenerPorIdAsync(identificador, cancelacion);

        if (usuario is null)
        {
            throw new ExcepcionRecursoNoEncontrado(NOMBRE_RECURSO, identificador);
        }

        return usuario;
    }

    private async Task ValidarNombreUsuarioUnicoAsync(
        string nombreUsuario,
        int? identificadorExcluido,
        CancellationToken cancelacion)
    {
        bool existe = await repositorioUsuarios.ExisteNombreUsuarioAsync(nombreUsuario, identificadorExcluido, cancelacion);

        if (existe)
        {
            throw new ExcepcionConflicto($"Ya existe un usuario con el nombre '{nombreUsuario}'.");
        }
    }
}
