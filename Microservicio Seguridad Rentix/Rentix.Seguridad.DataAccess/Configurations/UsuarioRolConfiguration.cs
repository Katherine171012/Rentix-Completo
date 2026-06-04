using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rentix.Seguridad.DataAccess.Entities;
using Rentix.Seguridad.DataAccess.Extensions;

namespace Rentix.Seguridad.DataAccess.Configurations;

public class UsuarioRolConfiguration : IEntityTypeConfiguration<UsuarioRolEntity>
{
    public void Configure(EntityTypeBuilder<UsuarioRolEntity> builder)
    {
        builder.ToTable("usuarios_roles");

        builder.HasKey(ur => ur.IdUsuarioRol);

        builder.Property(ur => ur.IdUsuarioRol).HasColumnName("id_usuario_rol").ValueGeneratedOnAdd();
        builder.Property(ur => ur.IdUsuario).HasColumnName("id_usuario").IsRequired();
        builder.Property(ur => ur.IdRol).HasColumnName("id_rol").IsRequired();
        builder.Property(ur => ur.EstadoUsuarioRol).HasColumnName("estado_usuario_rol").HasMaxLength(3).IsRequired();
        builder.Property(ur => ur.EsEliminado).HasColumnName("es_eliminado").IsRequired();
        builder.Property(ur => ur.Activo).HasColumnName("activo").IsRequired();
        builder.Property(ur => ur.FechaRegistroUtc).HasColumnName("fecha_registro_utc").IsTimestamptzUtc().IsRequired();
        builder.Property(ur => ur.CreadoPorUsuario).HasColumnName("creado_por_usuario").HasMaxLength(100).IsRequired();
        builder.Property(ur => ur.ModificadoPorUsuario).HasColumnName("modificado_por_usuario").HasMaxLength(100);
        builder.Property(ur => ur.FechaModificacionUtc).HasColumnName("fecha_modificacion_utc").IsTimestamptzUtc();
        builder.Property(ur => ur.RowVersion).HasColumnName("row_version").IsConcurrencyToken().IsRequired();

        builder.HasIndex(ur => new { ur.IdUsuario, ur.IdRol }).IsUnique();
    }
}
