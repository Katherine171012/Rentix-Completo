using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Configurations
{
    public class ConductorConfiguration : IEntityTypeConfiguration<ConductorEntity>
    {
        public void Configure(EntityTypeBuilder<ConductorEntity> builder)
        {
            builder.ToTable("CONDUCTORES");

            builder.HasKey(c => c.IdConductor);

            builder.Property(c => c.IdConductor)
                .HasColumnName("id_conductor")
                .ValueGeneratedOnAdd();

            builder.Property(c => c.ConductorGuid)
                .HasColumnName("conductor_guid")
                .IsRequired();

            builder.Property(c => c.CodigoConductor)
                .HasColumnName("codigo_conductor")
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(c => c.TipoIdentificacion)
                .HasColumnName("tipo_identificacion")
                .HasMaxLength(10)
                .IsRequired();

            builder.Property(c => c.NumeroIdentificacion)
                .HasColumnName("numero_identificacion")
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(c => c.ConNombre1)
                .HasColumnName("con_nombre1")
                .HasMaxLength(80)
                .IsRequired();

            builder.Property(c => c.ConNombre2)
                .HasColumnName("con_nombre2")
                .HasMaxLength(80)
                .IsRequired(false);

            builder.Property(c => c.ConApellido1)
                .HasColumnName("con_apellido1")
                .HasMaxLength(80)
                .IsRequired();

            builder.Property(c => c.ConApellido2)
                .HasColumnName("con_apellido2")
                .HasMaxLength(80)
                .IsRequired(false);

            builder.Property(c => c.NumeroLicencia)
                .HasColumnName("numero_licencia")
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(c => c.FechaVencimientoLicencia)
                .HasColumnName("fecha_vencimiento_licencia")
                .IsRequired();

            builder.Property(c => c.EdadConductor)
                .HasColumnName("edad_conductor")
                .IsRequired();

            builder.Property(c => c.ConTelefono)
                .HasColumnName("con_telefono")
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(c => c.ConCorreo)
                .HasColumnName("con_correo")
                .HasMaxLength(120)
                .IsRequired();

            builder.Property(c => c.EstadoConductor)
                .HasColumnName("estado_conductor")
                .HasMaxLength(3)
                .IsRequired();

            builder.Property(c => c.EsEliminado)
                .HasColumnName("es_eliminado")
                .IsRequired();

            builder.Property(c => c.FechaRegistroUtc)
                .HasColumnName("fecha_registro_utc")
                .IsRequired();

            builder.Property(c => c.CreadoPorUsuario)
                .HasColumnName("creado_por_usuario")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(c => c.ModificadoPorUsuario)
                .HasColumnName("modificado_por_usuario")
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(c => c.FechaModificacionUtc)
                .HasColumnName("fecha_modificacion_utc")
                .IsRequired(false);

            builder.Property(c => c.RowVersion)
                .HasColumnName("row_version")
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.Property(c => c.OrigenRegistro)
                .HasColumnName("origen_registro")
                .HasMaxLength(20)
                .IsRequired();

            // Índices
            builder.HasIndex(c => c.ConductorGuid)
                .IsUnique()
                .HasDatabaseName("UQ_CONDUCTORES_GUID");

            builder.HasIndex(c => c.CodigoConductor)
                .IsUnique()
                .HasDatabaseName("UQ_CONDUCTORES_CODIGO");

            builder.HasIndex(c => c.NumeroLicencia)
                .IsUnique()
                .HasDatabaseName("UQ_CONDUCTORES_LICENCIA");

            builder.HasIndex(c => c.NumeroIdentificacion)
                .IsUnique()
                .HasDatabaseName("UQ_CONDUCTORES_IDENTIFICACION");

            // Filtro lógico
            builder.HasQueryFilter(c => !c.EsEliminado);
        }
    }
}
