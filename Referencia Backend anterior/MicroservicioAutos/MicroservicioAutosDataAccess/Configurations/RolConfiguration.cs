using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Configurations
{
    public class RolConfiguration : IEntityTypeConfiguration<RolEntity>
    {
        public void Configure(EntityTypeBuilder<RolEntity> builder)
        {
            builder.ToTable("ROL");

            builder.HasKey(r => r.IdRol);

            builder.Property(r => r.IdRol)
                .HasColumnName("id_rol")
                .ValueGeneratedOnAdd();

            builder.Property(r => r.RolGuid)
                .HasColumnName("rol_guid")
                .IsRequired();

            builder.Property(r => r.NombreRol)
                .HasColumnName("nombre_rol")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(r => r.DescripcionRol)
                .HasColumnName("descripcion_rol")
                .HasMaxLength(200)
                .IsRequired(false);

            builder.Property(r => r.EstadoRol)
                .HasColumnName("estado_rol")
                .HasMaxLength(3)
                .IsRequired();

            builder.Property(r => r.EsEliminado)
                .HasColumnName("es_eliminado")
                .IsRequired();

            builder.Property(r => r.Activo)
                .HasColumnName("activo")
                .IsRequired();

            builder.Property(r => r.FechaRegistroUtc)
                .HasColumnName("fecha_registro_utc")
                .IsRequired();

            builder.Property(r => r.CreadoPorUsuario)
                .HasColumnName("creado_por_usuario")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(r => r.ModificadoPorUsuario)
                .HasColumnName("modificado_por_usuario")
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(r => r.FechaModificacionUtc)
                .HasColumnName("fecha_modificacion_utc")
                .IsRequired(false);

            builder.Property(r => r.RowVersion)
                .HasColumnName("row_version")
                .IsRowVersion()
                .IsConcurrencyToken();

            // Índices
            builder.HasIndex(r => r.RolGuid)
                .IsUnique()
                .HasDatabaseName("UQ_ROLES_GUID");

            builder.HasIndex(r => r.NombreRol)
                .IsUnique()
                .HasDatabaseName("UQ_ROLES_NOMBRE");

            // Filtro lógico
            builder.HasQueryFilter(r => !r.EsEliminado);
        }
    }
}
