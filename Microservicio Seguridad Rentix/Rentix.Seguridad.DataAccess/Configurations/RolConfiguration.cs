using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rentix.Seguridad.DataAccess.Entities;
using Rentix.Seguridad.DataAccess.Extensions;

namespace Rentix.Seguridad.DataAccess.Configurations;

public class RolConfiguration : IEntityTypeConfiguration<RolEntity>
{
    public void Configure(EntityTypeBuilder<RolEntity> builder)
    {
        builder.ToTable("rol");

        builder.HasKey(r => r.IdRol);

        builder.Property(r => r.IdRol).HasColumnName("id_rol").ValueGeneratedOnAdd();
        builder.Property(r => r.RolGuid).HasColumnName("rol_guid").IsRequired();
        builder.Property(r => r.NombreRol).HasColumnName("nombre_rol").HasMaxLength(50).IsRequired();
        builder.Property(r => r.DescripcionRol).HasColumnName("descripcion_rol").HasMaxLength(200);
        builder.Property(r => r.EstadoRol).HasColumnName("estado_rol").HasMaxLength(3).IsRequired();
        builder.Property(r => r.EsEliminado).HasColumnName("es_eliminado").IsRequired();
        builder.Property(r => r.Activo).HasColumnName("activo").IsRequired();
        builder.Property(r => r.FechaRegistroUtc).HasColumnName("fecha_registro_utc").IsTimestamptzUtc().IsRequired();
        builder.Property(r => r.CreadoPorUsuario).HasColumnName("creado_por_usuario").HasMaxLength(100).IsRequired();
        builder.Property(r => r.ModificadoPorUsuario).HasColumnName("modificado_por_usuario").HasMaxLength(100);
        builder.Property(r => r.FechaModificacionUtc).HasColumnName("fecha_modificacion_utc").IsTimestamptzUtc();
        builder.Property(r => r.RowVersion).HasColumnName("row_version").IsConcurrencyToken().IsRequired();

        builder.HasMany(r => r.UsuarioRoles)
            .WithOne(ur => ur.Rol)
            .HasForeignKey(ur => ur.IdRol)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(r => !r.EsEliminado);
    }
}
