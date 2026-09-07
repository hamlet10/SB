using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SB.GestionPagos.Domain.Entidades;

namespace SB.GestionPagos.Infrastructure.Persistencia.Configuraciones;

/// <summary>Mapeo relacional de los usuarios del sistema.</summary>
public class ConfiguracionUsuario : IEntityTypeConfiguration<Usuario>
{
    private const string NOMBRE_TABLA = "Usuarios";
    private const int LONGITUD_MAXIMA_NOMBRE_USUARIO = 50;
    private const int LONGITUD_MAXIMA_NOMBRE_COMPLETO = 150;
    private const int LONGITUD_MAXIMA_CORREO = 150;
    private const int LONGITUD_MAXIMA_HASH = 200;
    private const int LONGITUD_MAXIMA_SAL = 100;

    public void Configure(EntityTypeBuilder<Usuario> constructor)
    {
        constructor.ToTable(NOMBRE_TABLA);

        constructor.HasKey(usuario => usuario.Id);

        constructor.Property(usuario => usuario.NombreUsuario)
            .IsRequired()
            .HasMaxLength(LONGITUD_MAXIMA_NOMBRE_USUARIO);

        constructor.Property(usuario => usuario.NombreCompleto)
            .IsRequired()
            .HasMaxLength(LONGITUD_MAXIMA_NOMBRE_COMPLETO);

        constructor.Property(usuario => usuario.CorreoElectronico)
            .IsRequired()
            .HasMaxLength(LONGITUD_MAXIMA_CORREO);

        constructor.Property(usuario => usuario.HashContrasena)
            .IsRequired()
            .HasMaxLength(LONGITUD_MAXIMA_HASH);

        constructor.Property(usuario => usuario.SalContrasena)
            .IsRequired()
            .HasMaxLength(LONGITUD_MAXIMA_SAL);

        constructor.Property(usuario => usuario.Rol)
            .IsRequired()
            .HasConversion<int>();

        constructor.Property(usuario => usuario.EstaActivo).IsRequired();
        constructor.Property(usuario => usuario.FechaCreacion).IsRequired();

        constructor.HasIndex(usuario => usuario.NombreUsuario)
            .IsUnique()
            .HasDatabaseName("IX_Usuarios_NombreUsuario");
    }
}
