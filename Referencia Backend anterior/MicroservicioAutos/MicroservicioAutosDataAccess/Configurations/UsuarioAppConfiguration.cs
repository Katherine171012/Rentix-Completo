using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Configurations
{
    public class UsuarioAppConfiguration : IEntityTypeConfiguration<UsuarioAppEntity>
    {
        public void Configure(EntityTypeBuilder<UsuarioAppEntity> builder)
        {
            builder.ToTable("USUARIO_APP");

            builder.HasKey(u => u.IdUsuario);

            builder.Property(u => u.IdUsuario)
                .HasColumnName("id_usuario")
                .ValueGeneratedOnAdd();

            builder.Property(u => u.IdCliente)
                .HasColumnName("id_cliente")
                .IsRequired(false);

            builder.Property(u => u.UsuarioGuid)
                .HasColumnName("usuario_guid")
                .IsRequired();

            builder.Property(u => u.Username)
                .HasColumnName("username")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(u => u.Correo)
                .HasColumnName("correo")
                .HasMaxLength(120)
                .IsRequired();

            builder.Property(u => u.PasswordHash)
                .HasColumnName("password_hash")
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(u => u.PasswordSalt)
                .HasColumnName("password_salt")
                .HasMaxLength(250)
                .IsRequired();

            builder.Property(u => u.EstadoUsuario)
                .HasColumnName("estado_usuario")
                .HasMaxLength(3)
                .IsRequired();

            builder.Property(u => u.EsEliminado)
                .HasColumnName("es_eliminado")
                .IsRequired();

            builder.Property(u => u.Activo)
                .HasColumnName("activo")
                .IsRequired();

            builder.Property(u => u.FechaRegistroUtc)
                .HasColumnName("fecha_registro_utc")
                .IsRequired();

            builder.Property(u => u.CreadoPorUsuario)
                .HasColumnName("creado_por_usuario")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(u => u.ModificadoPorUsuario)
                .HasColumnName("modificado_por_usuario")
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(u => u.FechaModificacionUtc)
                .HasColumnName("fecha_modificacion_utc")
                .IsRequired(false);

            builder.Property(u => u.RowVersion)
                .HasColumnName("row_version")
                .IsRowVersion()
                .IsConcurrencyToken();

            // Índices
            builder.HasIndex(u => u.UsuarioGuid)
                .IsUnique()
                .HasDatabaseName("UQ_USUARIOS_APP_GUID");

            builder.HasIndex(u => u.Username)
                .IsUnique()
                .HasDatabaseName("UQ_USUARIOS_APP_USERNAME");

            builder.HasIndex(u => u.Correo)
                .IsUnique()
                .HasDatabaseName("UQ_USUARIOS_APP_CORREO");

            builder.HasOne(u => u.Cliente)
                .WithMany()
                .HasForeignKey(u => u.IdCliente)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(u => u.IdCliente)
                .IsUnique()
                .HasFilter("[id_cliente] IS NOT NULL")
                .HasDatabaseName("UQ_USUARIO_APP_ID_CLIENTE");

            // Filtro lógico
            builder.HasQueryFilter(u => !u.EsEliminado);
        }
    }
}
