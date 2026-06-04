using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Configurations
{
    public class ReservaExtraConfiguration : IEntityTypeConfiguration<ReservaExtraEntity>
    {
        public void Configure(EntityTypeBuilder<ReservaExtraEntity> builder)
        {
            builder.ToTable("reserva_x_extra");

            builder.HasKey(r => r.IdReservaXExtra);

            builder.Property(r => r.IdReservaXExtra)
                .HasColumnName("id_reserva_x_extra")
                .ValueGeneratedOnAdd();

            builder.Property(r => r.RxeIdReserva)
                .HasColumnName("rxe_id_reserva")
                .IsRequired();

            builder.Property(r => r.RxeIdExtra)
                .HasColumnName("rxe_id_extra")
                .IsRequired();

            builder.Property(r => r.RxeCantidad)
                .HasColumnName("rxe_cantidad")
                .IsRequired();

            builder.Property(r => r.RxePrecioPorDia)
                .HasColumnName("rxe_precio_por_dia")
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            builder.Property(r => r.RxeTotal)
                .HasColumnName("rxe_total")
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            builder.Property(r => r.RxeEstado)
                .HasColumnName("rxe_estado")
                .HasMaxLength(10)
                .IsRequired();

            builder.Property(r => r.RxeFechaRegistroUtc)
                .HasColumnName("rxe_fecha_registro_utc")
                .IsRequired();

            // Relaciones
            builder.HasOne(r => r.Reserva)
                .WithMany(rv => rv.ReservaExtras)
                .HasForeignKey(r => r.RxeIdReserva)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Extra)
                .WithMany(e => e.ReservaExtras)
                .HasForeignKey(r => r.RxeIdExtra)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
