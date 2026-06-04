using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Configurations
{
    public class UsuarioRolConfiguration : IEntityTypeConfiguration<UsuarioRolEntity>
    {
        public void Configure(EntityTypeBuilder<UsuarioRolEntity> builder)
        {
            builder.ToTable("USUARIOS_ROLES");

            builder.HasKey(ur => ur.IdUsuarioRol);

            builder.Property(ur => ur.IdUsuarioRol)
                .HasColumnName("id_usuario_rol")
                .ValueGeneratedOnAdd();

            builder.Property(ur => ur.IdUsuario)
                .HasColumnName("id_usuario")
                .IsRequired();

            builder.Property(ur => ur.IdRol)
                .HasColumnName("id_rol")
                .IsRequired();

            builder.Property(ur => ur.EstadoUsuarioRol)
                .HasColumnName("estado_usuario_rol")
                .HasMaxLength(3)
                .IsRequired();

            builder.Property(ur => ur.EsEliminado)
                .HasColumnName("es_eliminado")
                .IsRequired();

            builder.Property(ur => ur.Activo)
                .HasColumnName("activo")
                .IsRequired();

            builder.Property(ur => ur.FechaRegistroUtc)
                .HasColumnName("fecha_registro_utc")
                .IsRequired();

            builder.Property(ur => ur.CreadoPorUsuario)
                .HasColumnName("creado_por_usuario")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(ur => ur.ModificadoPorUsuario)
                .HasColumnName("modificado_por_usuario")
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(ur => ur.FechaModificacionUtc)
                .HasColumnName("fecha_modificacion_utc")
                .IsRequired(false);

            builder.Property(ur => ur.RowVersion)
                .HasColumnName("row_version")
                .IsRowVersion()
                .IsConcurrencyToken();

            // Relaciones
            builder.HasOne(ur => ur.Usuario)
                .WithMany(u => u.UsuarioRoles)
                .HasForeignKey(ur => ur.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ur => ur.Rol)
                .WithMany(r => r.UsuarioRoles)
                .HasForeignKey(ur => ur.IdRol)
                .OnDelete(DeleteBehavior.Restrict);

            // Índice único compuesto
            builder.HasIndex(ur => new { ur.IdUsuario, ur.IdRol })
                .IsUnique()
                .HasDatabaseName("UQ_USUARIOS_ROLES_USUARIO_ROL");
        }
    }
}
