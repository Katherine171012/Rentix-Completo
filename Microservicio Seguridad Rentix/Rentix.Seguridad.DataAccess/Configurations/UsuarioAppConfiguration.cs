using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rentix.Seguridad.DataAccess.Entities;
using Rentix.Seguridad.DataAccess.Extensions;

namespace Rentix.Seguridad.DataAccess.Configurations;

public class UsuarioAppConfiguration : IEntityTypeConfiguration<UsuarioAppEntity>
{
    public void Configure(EntityTypeBuilder<UsuarioAppEntity> builder)
    {
        builder.ToTable("usuario_app");

        builder.HasKey(u => u.IdUsuario);

        builder.Property(u => u.IdUsuario).HasColumnName("id_usuario").ValueGeneratedOnAdd();
        builder.Property(u => u.IdCliente).HasColumnName("id_cliente").IsRequired();
        builder.Property(u => u.UsuarioGuid).HasColumnName("usuario_guid").IsRequired();
        builder.Property(u => u.Username).HasColumnName("username").HasMaxLength(50).IsRequired();
        builder.Property(u => u.Correo).HasColumnName("correo").HasMaxLength(120).IsRequired();
        builder.Property(u => u.PasswordHash).HasColumnName("password_hash").HasMaxLength(500).IsRequired();
        builder.Property(u => u.PasswordSalt).HasColumnName("password_salt").HasMaxLength(250).IsRequired();
        builder.Property(u => u.EstadoUsuario).HasColumnName("estado_usuario").HasMaxLength(3).IsRequired();
        builder.Property(u => u.EsEliminado).HasColumnName("es_eliminado").IsRequired();
        builder.Property(u => u.Activo).HasColumnName("activo").IsRequired();
        builder.Property(u => u.FechaRegistroUtc).HasColumnName("fecha_registro_utc").IsTimestamptzUtc().IsRequired();
        builder.Property(u => u.CreadoPorUsuario).HasColumnName("creado_por_usuario").HasMaxLength(100).IsRequired();
        builder.Property(u => u.ModificadoPorUsuario).HasColumnName("modificado_por_usuario").HasMaxLength(100);
        builder.Property(u => u.FechaModificacionUtc).HasColumnName("fecha_modificacion_utc").IsTimestamptzUtc();
        builder.Property(u => u.RowVersion).HasColumnName("row_version").IsConcurrencyToken().IsRequired();

        builder.HasMany(u => u.UsuarioRoles)
            .WithOne(ur => ur.Usuario)
            .HasForeignKey(ur => ur.IdUsuario)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(u => !u.EsEliminado);
    }
}
