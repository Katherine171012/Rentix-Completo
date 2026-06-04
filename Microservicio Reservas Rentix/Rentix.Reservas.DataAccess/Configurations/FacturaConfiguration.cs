using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rentix.Reservas.DataAccess.Entities;
using Rentix.Reservas.DataAccess.Extensions;

namespace Rentix.Reservas.DataAccess.Configurations;

public class FacturaConfiguration : IEntityTypeConfiguration<FacturaEntity>
{
    public void Configure(EntityTypeBuilder<FacturaEntity> builder)
    {
        builder.ToTable("facturas");

        builder.HasKey(f => f.IdFactura);
        builder.Property(f => f.IdFactura).HasColumnName("id_factura");
        builder.Property(f => f.GuidFactura).HasColumnName("guid_factura").IsRequired();
        builder.Property(f => f.IdCliente).HasColumnName("id_cliente").IsRequired();
        builder.Property(f => f.FechaEmision).HasColumnName("fecha_emision").IsTimestamptzUtc().IsRequired();
        builder.Property(f => f.Subtotal).HasColumnName("subtotal").HasPrecision(12, 2).IsRequired();
        builder.Property(f => f.ValorIva).HasColumnName("valor_iva").HasPrecision(12, 2).IsRequired();
        builder.Property(f => f.Total).HasColumnName("total").HasPrecision(12, 2).IsRequired();
        builder.Property(f => f.ObservacionesFactura).HasColumnName("observaciones_factura").HasMaxLength(300);
        builder.Property(f => f.OrigenCanalFactura).HasColumnName("origen_canal_factura").HasMaxLength(50);
        builder.Property(f => f.Estado).HasColumnName("estado").HasMaxLength(3).IsRequired();
        builder.Property(f => f.FechaInhabilitacionUtc).HasColumnName("fecha_inhabilitacion_utc").IsTimestamptzUtc();
        builder.Property(f => f.EsEliminado).HasColumnName("es_eliminado").IsRequired();
        builder.Property(f => f.FechaRegistroUtc).HasColumnName("fecha_registro_utc").IsTimestamptzUtc().IsRequired();
        builder.Property(f => f.CreadoPorUsuario).HasColumnName("creado_por_usuario").HasMaxLength(100).IsRequired();
        builder.Property(f => f.ModificadoPorUsuario).HasColumnName("modificado_por_usuario").HasMaxLength(100);
        builder.Property(f => f.FechaModificacionUtc).HasColumnName("fecha_modificacion_utc").IsTimestamptzUtc();
        builder.Property(f => f.ModificacionIp).HasColumnName("modificacion_ip").HasMaxLength(45);
        builder.Property(f => f.ServicioOrigen).HasColumnName("servicio_origen").HasMaxLength(50).IsRequired();
        builder.Property(f => f.MotivoInhabilitacion).HasColumnName("motivo_inhabilitacion").HasMaxLength(250);
        builder.Property(f => f.RowVersion).HasColumnName("row_version").IsConcurrencyToken().IsRequired();
        builder.Property(f => f.IdReserva).HasColumnName("id_reserva").IsRequired();
        builder.Property(f => f.NumeroFactura).HasColumnName("numero_factura").HasMaxLength(40).IsRequired();

        builder.HasIndex(f => f.GuidFactura).IsUnique();
        builder.HasIndex(f => f.NumeroFactura).IsUnique();

        builder.HasOne<ReservaEntity>()
            .WithMany()
            .HasForeignKey(f => f.IdReserva)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(f => !f.EsEliminado);
    }
}
