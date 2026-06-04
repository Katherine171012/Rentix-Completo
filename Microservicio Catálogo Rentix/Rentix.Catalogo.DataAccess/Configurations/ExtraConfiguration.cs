using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rentix.Catalogo.DataAccess.Constants;
using Rentix.Catalogo.DataAccess.Entities;
using Rentix.Catalogo.DataAccess.Extensions;

namespace Rentix.Catalogo.DataAccess.Configurations;

public class ExtraConfiguration : IEntityTypeConfiguration<ExtraEntity>
{
    public void Configure(EntityTypeBuilder<ExtraEntity> builder)
    {
        builder.ToTable("extras");

        builder.HasKey(e => e.IdExtra);
        builder.Property(e => e.IdExtra).HasColumnName("id_extra");
        builder.Property(e => e.ExtraGuid).HasColumnName("extra_guid").IsRequired();
        builder.Property(e => e.CodigoExtra).HasColumnName("codigo_extra").HasMaxLength(20).IsRequired();
        builder.Property(e => e.NombreExtra).HasColumnName("nombre_extra").HasMaxLength(100).IsRequired();
        builder.Property(e => e.DescripcionExtra).HasColumnName("descripcion_extra").HasMaxLength(250).IsRequired();
        builder.Property(e => e.ValorFijo).HasColumnName("valor_fijo").HasColumnType("numeric(10,2)").IsRequired();
        builder.Property(e => e.EstadoExtra).HasColumnName("estado_extra").HasMaxLength(3).IsRequired()
            .HasDefaultValue(CatalogoEstados.Activo);
        builder.Property(e => e.EsEliminado).HasColumnName("es_eliminado").IsRequired().HasDefaultValue(false);
        builder.Property(e => e.FechaRegistroUtc).HasColumnName("fecha_registro_utc").IsTimestamptzUtc().IsRequired();
        builder.Property(e => e.CreadoPorUsuario).HasColumnName("creado_por_usuario").HasMaxLength(100).IsRequired();
        builder.Property(e => e.ModificadoPorUsuario).HasColumnName("modificado_por_usuario").HasMaxLength(100);
        builder.Property(e => e.FechaModificacionUtc).HasColumnName("fecha_modificacion_utc").IsTimestamptzUtc();
        builder.Property(e => e.ModificadoDesdeIp).HasColumnName("modificado_desde_ip").HasMaxLength(45);
        builder.Property(e => e.FechaInhabilitacionUtc).HasColumnName("fecha_inhabilitacion_utc").IsTimestamptzUtc();
        builder.Property(e => e.RowVersion).HasColumnName("row_version").IsConcurrencyToken().IsRequired();
        builder.Property(e => e.OrigenRegistro).HasColumnName("origen_registro").HasMaxLength(20).IsRequired();
        builder.Property(e => e.MotivoInhabilitacion).HasColumnName("motivo_inhabilitacion").HasMaxLength(200);

        builder.HasQueryFilter(e => !e.EsEliminado);
    }
}
