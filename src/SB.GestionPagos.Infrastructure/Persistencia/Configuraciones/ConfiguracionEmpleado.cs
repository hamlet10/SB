using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SB.GestionPagos.Domain.Comun;
using SB.GestionPagos.Domain.Entidades;

namespace SB.GestionPagos.Infrastructure.Persistencia.Configuraciones;

/// <summary>
/// Mapeo relacional de la raiz de la jerarquia de empleados.
/// Los indices declarados sostienen los filtros de la pantalla de consulta (RF-04)
/// para que la busqueda se resuelva en el motor y no en memoria.
/// </summary>
public class ConfiguracionEmpleado : IEntityTypeConfiguration<Empleado>
{
    private const string NOMBRE_TABLA = "Empleados";

    public void Configure(EntityTypeBuilder<Empleado> constructor)
    {
        constructor.ToTable(NOMBRE_TABLA);

        constructor.HasKey(empleado => empleado.Id);

        constructor.Property(empleado => empleado.Id)
            .ValueGeneratedOnAdd();

        constructor.Property(empleado => empleado.PrimerNombre)
            .IsRequired()
            .HasMaxLength(ConstantesEmpleado.LONGITUD_MAXIMA_NOMBRE);

        constructor.Property(empleado => empleado.ApellidoPaterno)
            .IsRequired()
            .HasMaxLength(ConstantesEmpleado.LONGITUD_MAXIMA_APELLIDO);

        constructor.Property(empleado => empleado.NumeroSeguroSocial)
            .IsRequired()
            .HasMaxLength(ConstantesEmpleado.LONGITUD_MAXIMA_NUMERO_SEGURO_SOCIAL);

        constructor.Property(empleado => empleado.Departamento)
            .IsRequired()
            .HasMaxLength(ConstantesEmpleado.LONGITUD_MAXIMA_DEPARTAMENTO);

        constructor.Property(empleado => empleado.Estado)
            .IsRequired()
            .HasConversion<int>();

        constructor.Property(empleado => empleado.FechaCreacion).IsRequired();
        constructor.Property(empleado => empleado.FechaActualizacion).IsRequired();

        constructor.HasIndex(empleado => empleado.NumeroSeguroSocial)
            .IsUnique()
            .HasDatabaseName("IX_Empleados_NumeroSeguroSocial");

        constructor.HasIndex(empleado => empleado.Departamento)
            .HasDatabaseName("IX_Empleados_Departamento");

        constructor.HasIndex(empleado => empleado.Estado)
            .HasDatabaseName("IX_Empleados_Estado");

        constructor.HasIndex(empleado => new { empleado.ApellidoPaterno, empleado.PrimerNombre })
            .HasDatabaseName("IX_Empleados_Nombre");
    }
}
