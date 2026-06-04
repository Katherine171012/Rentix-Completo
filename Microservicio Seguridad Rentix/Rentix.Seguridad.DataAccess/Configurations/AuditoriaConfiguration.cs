using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rentix.Seguridad.DataAccess.Entities;
using Rentix.Seguridad.DataAccess.Extensions;

namespace Rentix.Seguridad.DataAccess.Configurations;

public class AuditoriaConfiguration : IEntityTypeConfiguration<AuditoriaEntity>
{
    public void Configure(EntityTypeBuilder<AuditoriaEntity> builder)
    {
        builder.ToTable("auditoria");

        builder.HasKey(a => a.IdAuditoria);

        builder.Property(a => a.IdAuditoria).HasColumnName("id_auditoria").ValueGeneratedOnAdd();
        builder.Property(a => a.AuditoriaGuid).HasColumnName("auditoria_guid").IsRequired();
        builder.Property(a => a.TablaAfectada).HasColumnName("tabla_afectada").HasMaxLength(100).IsRequired();
        builder.Property(a => a.Operacion).HasColumnName("operacion").HasMaxLength(10).IsRequired();
        builder.Property(a => a.IdRegistroAfectado).HasColumnName("id_registro_afectado").HasMaxLength(100);
        builder.Property(a => a.DatosAnteriores).HasColumnName("datos_anteriores");
        builder.Property(a => a.DatosNuevos).HasColumnName("datos_nuevos");
        builder.Property(a => a.UsuarioEjecutor).HasColumnName("usuario_ejecutor").HasMaxLength(100).IsRequired();
        builder.Property(a => a.IpOrigen).HasColumnName("ip_origen").HasMaxLength(45);
        builder.Property(a => a.FechaEventoUtc).HasColumnName("fecha_evento_utc").IsTimestamptzUtc().IsRequired();
        builder.Property(a => a.Activo).HasColumnName("activo").IsRequired();
        builder.Property(a => a.RowVersion).HasColumnName("row_version").IsConcurrencyToken().IsRequired();
    }
}
