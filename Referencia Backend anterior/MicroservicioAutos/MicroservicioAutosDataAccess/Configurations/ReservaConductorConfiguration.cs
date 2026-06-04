using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Configurations
{
    public class ReservaConductorConfiguration : IEntityTypeConfiguration<ReservaConductorEntity>
    {
        public void Configure(EntityTypeBuilder<ReservaConductorEntity> builder)
        {
            builder.ToTable("reserva_x_conductor");

            builder.HasKey(r => r.IdReservaXConductor);

            builder.Property(r => r.IdReservaXConductor)
                .HasColumnName("id_reserva_x_conductor")
                .ValueGeneratedOnAdd();

            builder.Property(r => r.RxcIdReserva)
                .HasColumnName("rxc_id_reserva")
                .IsRequired();

            builder.Property(r => r.RxcIdConductor)
                .HasColumnName("rxc_id_conductor")
                .IsRequired();

            builder.Property(r => r.RxcEsPrincipal)
                .HasColumnName("rxc_es_principal")
                .IsRequired();

            builder.Property(r => r.RxcEstado)
                .HasColumnName("rxc_estado")
                .HasMaxLength(10)
                .IsRequired();

            builder.Property(r => r.RxcFechaRegistroUtc)
                .HasColumnName("rxc_fecha_registro_utc")
                .IsRequired();

            // Relaciones
            builder.HasOne(r => r.Reserva)
                .WithMany(rv => rv.ReservaConductores)
                .HasForeignKey(r => r.RxcIdReserva)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Conductor)
                .WithMany(c => c.ReservaConductores)
                .HasForeignKey(r => r.RxcIdConductor)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
