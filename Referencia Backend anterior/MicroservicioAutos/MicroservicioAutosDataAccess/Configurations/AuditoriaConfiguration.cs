using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Configurations
{
    public class AuditoriaConfiguration : IEntityTypeConfiguration<AuditoriaEntity>
    {
        public void Configure(EntityTypeBuilder<AuditoriaEntity> builder)
        {
            builder.ToTable("AUDITORIA");

            builder.HasKey(a => a.IdAuditoria);

            builder.Property(a => a.IdAuditoria)
                .HasColumnName("id_auditoria")
                .ValueGeneratedOnAdd();

            builder.Property(a => a.AuditoriaGuid)
                .HasColumnName("auditoria_guid")
                .IsRequired();

            builder.Property(a => a.TablaAfectada)
                .HasColumnName("tabla_afectada")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(a => a.Operacion)
                .HasColumnName("operacion")
                .HasMaxLength(10)
                .IsRequired();

            builder.Property(a => a.IdRegistroAfectado)
                .HasColumnName("id_registro_afectado")
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(a => a.DatosAnteriores)
                .HasColumnName("datos_anteriores")
                .IsRequired(false);

            builder.Property(a => a.DatosNuevos)
                .HasColumnName("datos_nuevos")
                .IsRequired(false);

            builder.Property(a => a.UsuarioEjecutor)
                .HasColumnName("usuario_ejecutor")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(a => a.IpOrigen)
                .HasColumnName("ip_origen")
                .HasMaxLength(45)
                .IsRequired(false);

            builder.Property(a => a.FechaEventoUtc)
                .HasColumnName("fecha_evento_utc")
                .IsRequired();

            builder.Property(a => a.Activo)
                .HasColumnName("activo")
                .IsRequired();

            builder.Property(a => a.RowVersion)
                .HasColumnName("row_version")
                .IsRowVersion()
                .IsConcurrencyToken();

            // Índices
            builder.HasIndex(a => a.AuditoriaGuid)
                .IsUnique()
                .HasDatabaseName("UQ_AUDITORIA_GUID");

            builder.HasIndex(a => a.TablaAfectada)
                .HasDatabaseName("IX_AUDITORIA_TABLA_AFECTADA");

            builder.HasIndex(a => a.FechaEventoUtc)
                .HasDatabaseName("IX_AUDITORIA_FECHA_EVENTO");

            builder.HasIndex(a => a.UsuarioEjecutor)
                .HasDatabaseName("IX_AUDITORIA_USUARIO_EJECUTOR");
        }
    }
}
