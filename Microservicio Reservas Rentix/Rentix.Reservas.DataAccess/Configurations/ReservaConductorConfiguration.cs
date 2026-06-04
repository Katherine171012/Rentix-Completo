using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rentix.Reservas.DataAccess.Constants;
using Rentix.Reservas.DataAccess.Entities;
using Rentix.Reservas.DataAccess.Extensions;

namespace Rentix.Reservas.DataAccess.Configurations;

public class ReservaConductorConfiguration : IEntityTypeConfiguration<ReservaConductorEntity>
{
    public void Configure(EntityTypeBuilder<ReservaConductorEntity> builder)
    {
        builder.ToTable("res_x_con");

        builder.HasKey(e => e.IdReservaConductor);
        builder.Property(e => e.IdReservaConductor).HasColumnName("id_reserva_conductor");
        builder.Property(e => e.ReservaConductorGuid).HasColumnName("reserva_conductor_guid").IsRequired();
        builder.Property(e => e.IdReserva).HasColumnName("id_reserva").IsRequired();
        builder.Property(e => e.IdConductor).HasColumnName("id_conductor").IsRequired();
        builder.Property(e => e.TipoConductor).HasColumnName("tipo_conductor").HasMaxLength(3).IsRequired();
        builder.Property(e => e.EsPrincipal).HasColumnName("es_principal").IsRequired();
        builder.Property(e => e.FechaAsignacionUtc).HasColumnName("fecha_asignacion_utc").IsTimestamptzUtc().IsRequired();
        builder.Property(e => e.EstadoReservaConductor).HasColumnName("estado_reserva_conductor").HasMaxLength(3).IsRequired()
            .HasDefaultValue(ReservaConductorEstados.Activo);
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

        builder.HasIndex(e => e.ReservaConductorGuid).IsUnique();
        builder.HasIndex(e => new { e.IdReserva, e.IdConductor }).IsUnique();

        builder.HasOne<ReservaEntity>()
            .WithMany()
            .HasForeignKey(e => e.IdReserva)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(e => !e.EsEliminado);
    }
}
