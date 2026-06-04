using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rentix.Reservas.DataAccess.Constants;
using Rentix.Reservas.DataAccess.Entities;
using Rentix.Reservas.DataAccess.Extensions;

namespace Rentix.Reservas.DataAccess.Configurations;

public class ReservaConfiguration : IEntityTypeConfiguration<ReservaEntity>
{
    public void Configure(EntityTypeBuilder<ReservaEntity> builder)
    {
        builder.ToTable("reservas");

        builder.HasKey(r => r.IdReserva);
        builder.Property(r => r.IdReserva).HasColumnName("id_reserva");
        builder.Property(r => r.GuidReserva).HasColumnName("guid_reserva").IsRequired();
        builder.Property(r => r.CodigoReserva).HasColumnName("codigo_reserva").HasMaxLength(40).IsRequired();
        builder.Property(r => r.IdCliente).HasColumnName("id_cliente").IsRequired();
        builder.Property(r => r.IdVehiculo).HasColumnName("id_vehiculo").IsRequired();
        builder.Property(r => r.IdLocalizacionRecogida).HasColumnName("id_localizacion_recogida").IsRequired();
        builder.Property(r => r.IdLocalizacionDevolucion).HasColumnName("id_localizacion_devolucion").IsRequired();
        builder.Property(r => r.FechaReservaUtc).HasColumnName("fecha_reserva_utc").IsTimestamptzUtc().IsRequired();
        builder.Property(r => r.FechaRecogida).HasColumnName("fecha_recogida").IsRequired();
        builder.Property(r => r.HoraRecogida).HasColumnName("hora_recogida").IsRequired();
        builder.Property(r => r.FechaDevolucion).HasColumnName("fecha_devolucion").IsRequired();
        builder.Property(r => r.HoraDevolucion).HasColumnName("hora_devolucion").IsRequired();
        builder.Property(r => r.FechaHoraRecogida).HasColumnName("fecha_hora_recogida").IsTimestamptzUtc().IsRequired();
        builder.Property(r => r.FechaHoraDevolucion).HasColumnName("fecha_hora_devolucion").IsTimestamptzUtc().IsRequired();
        builder.Property(r => r.EdadConductorPrincipal).HasColumnName("edad_conductor_principal").IsRequired();
        builder.Property(r => r.CantidadDiasReserva).HasColumnName("cantidad_dias_reserva").IsRequired();
        builder.Property(r => r.SubtotalReserva).HasColumnName("subtotal_reserva").HasPrecision(12, 2).IsRequired();
        builder.Property(r => r.ValorIva).HasColumnName("valor_iva").HasPrecision(12, 2).IsRequired();
        builder.Property(r => r.TotalReserva).HasColumnName("total_reserva").HasPrecision(12, 2).IsRequired();
        builder.Property(r => r.ObservacionesReserva).HasColumnName("observaciones_reserva").HasMaxLength(300);
        builder.Property(r => r.OrigenCanalReserva).HasColumnName("origen_canal_reserva").HasMaxLength(50).IsRequired();
        builder.Property(r => r.EstadoReserva).HasColumnName("estado_reserva").HasMaxLength(3).IsRequired()
            .HasDefaultValue(ReservaEstados.Pendiente);
        builder.Property(r => r.FechaConfirmacionUtc).HasColumnName("fecha_confirmacion_utc").IsTimestamptzUtc();
        builder.Property(r => r.FechaCancelacionUtc).HasColumnName("fecha_cancelacion_utc").IsTimestamptzUtc();
        builder.Property(r => r.MotivoCancelacion).HasColumnName("motivo_cancelacion").HasMaxLength(250);
        builder.Property(r => r.EsEliminado).HasColumnName("es_eliminado").IsRequired();
        builder.Property(r => r.FechaInhabilitacionUtc).HasColumnName("fecha_inhabilitacion_utc").IsTimestamptzUtc();
        builder.Property(r => r.MotivoInhabilitacion).HasColumnName("motivo_inhabilitacion").HasMaxLength(250);
        builder.Property(r => r.FechaRegistroUtc).HasColumnName("fecha_registro_utc").IsTimestamptzUtc().IsRequired();
        builder.Property(r => r.CreadoPorUsuario).HasColumnName("creado_por_usuario").HasMaxLength(100).IsRequired();
        builder.Property(r => r.ModificadoPorUsuario).HasColumnName("modificado_por_usuario").HasMaxLength(100);
        builder.Property(r => r.FechaModificacionUtc).HasColumnName("fecha_modificacion_utc").IsTimestamptzUtc();
        builder.Property(r => r.ModificacionIp).HasColumnName("modificacion_ip").HasMaxLength(45);
        builder.Property(r => r.ServicioOrigen).HasColumnName("servicio_origen").HasMaxLength(50).IsRequired();
        builder.Property(r => r.RowVersion).HasColumnName("row_version").IsConcurrencyToken().IsRequired();
        builder.Property(r => r.FechaInicio).HasColumnName("fecha_inicio").IsTimestamptzUtc().IsRequired();
        builder.Property(r => r.FechaFin).HasColumnName("fecha_fin").IsTimestamptzUtc().IsRequired();

        builder.HasIndex(r => r.CodigoReserva).IsUnique();
        builder.HasIndex(r => r.GuidReserva).IsUnique();

        builder.HasQueryFilter(r => !r.EsEliminado);
    }
}
