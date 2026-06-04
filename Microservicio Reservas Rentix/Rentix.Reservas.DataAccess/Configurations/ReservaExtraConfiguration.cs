using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rentix.Reservas.DataAccess.Constants;
using Rentix.Reservas.DataAccess.Entities;
using Rentix.Reservas.DataAccess.Extensions;

namespace Rentix.Reservas.DataAccess.Configurations;

public class ReservaExtraConfiguration : IEntityTypeConfiguration<ReservaExtraEntity>
{
    public void Configure(EntityTypeBuilder<ReservaExtraEntity> builder)
    {
        builder.ToTable("res_x_xtras");

        builder.HasKey(e => e.IdReservaExtra);
        builder.Property(e => e.IdReservaExtra).HasColumnName("id_reserva_extra");
        builder.Property(e => e.ReservaExtraGuid).HasColumnName("reserva_extra_guid").IsRequired();
        builder.Property(e => e.IdReserva).HasColumnName("id_reserva").IsRequired();
        builder.Property(e => e.IdExtra).HasColumnName("id_extra").IsRequired();
        builder.Property(e => e.Cantidad).HasColumnName("cantidad").IsRequired();
        builder.Property(e => e.ValorUnitarioExtra).HasColumnName("valor_unitario_extra").HasPrecision(10, 2).IsRequired();
        builder.Property(e => e.SubtotalExtra).HasColumnName("subtotal_extra").HasPrecision(10, 2).IsRequired();
        builder.Property(e => e.EstadoReservaExtra).HasColumnName("estado_reserva_extra").HasMaxLength(3).IsRequired()
            .HasDefaultValue(ReservaExtraEstados.Activo);
        builder.Property(e => e.EsEliminado).HasColumnName("es_eliminado").IsRequired();
        builder.Property(e => e.FechaRegistroUtc).HasColumnName("fecha_registro_utc").IsTimestamptzUtc().IsRequired();
        builder.Property(e => e.CreadoPorUsuario).HasColumnName("creado_por_usuario").HasMaxLength(100).IsRequired();
        builder.Property(e => e.ModificadoPorUsuario).HasColumnName("modificado_por_usuario").HasMaxLength(100);
        builder.Property(e => e.FechaModificacionUtc).HasColumnName("fecha_modificacion_utc").IsTimestamptzUtc();
        builder.Property(e => e.ModificadoDesdeIp).HasColumnName("modificado_desde_ip").HasMaxLength(45);
        builder.Property(e => e.FechaInhabilitacionUtc).HasColumnName("fecha_inhabilitacion_utc").IsTimestamptzUtc();
        builder.Property(e => e.MotivoInhabilitacion).HasColumnName("motivo_inhabilitacion").HasMaxLength(200);
        builder.Property(e => e.RowVersion).HasColumnName("row_version").IsConcurrencyToken().IsRequired();
        builder.Property(e => e.OrigenRegistro).HasColumnName("origen_registro").HasMaxLength(20).IsRequired();

        builder.HasIndex(e => e.ReservaExtraGuid).IsUnique();
        builder.HasIndex(e => new { e.IdReserva, e.IdExtra }).IsUnique();

        builder.HasOne<ReservaEntity>()
            .WithMany()
            .HasForeignKey(e => e.IdReserva)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(e => !e.EsEliminado);
    }
}
