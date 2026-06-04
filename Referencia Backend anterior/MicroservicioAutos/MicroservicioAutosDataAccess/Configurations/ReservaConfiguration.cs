using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Configurations
{
    public class ReservaConfiguration : IEntityTypeConfiguration<ReservaEntity>
    {
        public void Configure(EntityTypeBuilder<ReservaEntity> builder)
        {
            builder.ToTable("reserva");

            builder.HasKey(r => r.IdReserva);

            builder.Property(r => r.IdReserva)
                .HasColumnName("id_reserva")
                .ValueGeneratedOnAdd();

            builder.Property(r => r.ResIdCliente)
                .HasColumnName("res_id_cliente")
                .IsRequired();

            builder.Property(r => r.ResIdVehiculo)
                .HasColumnName("res_id_vehiculo")
                .IsRequired();

            builder.Property(r => r.ResFechaInicio)
                .HasColumnName("res_fecha_inicio")
                .IsRequired();

            builder.Property(r => r.ResFechaFin)
                .HasColumnName("res_fecha_fin")
                .IsRequired();

            builder.Property(r => r.ResPrecioPorDia)
                .HasColumnName("res_precio_por_dia")
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            builder.Property(r => r.ResSubtotal)
                .HasColumnName("res_subtotal")
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            builder.Property(r => r.ResTotalExtra)
                .HasColumnName("res_total_extra")
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            builder.Property(r => r.ResTotal)
                .HasColumnName("res_total")
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            builder.Property(r => r.ResEstado)
                .HasColumnName("res_estado")
                .HasMaxLength(10)
                .IsRequired()
                .HasDefaultValue(ReservaEstados.Pendiente);

            builder.Property(r => r.ResObservacion)
                .HasColumnName("res_observacion")
                .HasMaxLength(250)
                .IsRequired(false);

            builder.Property(r => r.ResFechaConfirmacionUtc)
                .HasColumnName("res_fecha_confirmacion_utc")
                .IsRequired(false);

            builder.Property(r => r.ResFechaCancelacionUtc)
                .HasColumnName("res_fecha_cancelacion_utc")
                .IsRequired(false);

            builder.Property(r => r.ResFechaEliminacionUtc)
                .HasColumnName("res_fecha_eliminacion_utc")
                .IsRequired(false);

            builder.Property(r => r.ResEsEliminado)
                .HasColumnName("res_es_eliminado")
                .IsRequired();

            builder.Property(r => r.ResCreadoPorUsuario)
                .HasColumnName("res_creado_por_usuario")
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(r => r.ResFechaRegistroUtc)
                .HasColumnName("res_fecha_registro_utc")
                .IsRequired();

            builder.Property(r => r.ResModificadoPorUsuario)
                .HasColumnName("res_modificado_por_usuario")
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(r => r.ResFechaModificacionUtc)
                .HasColumnName("res_fecha_modificacion_utc")
                .IsRequired(false);

            builder.Property(r => r.ResModificadoDesde)
                .HasColumnName("res_modificado_desde")
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(r => r.ResAccionUltima)
                .HasColumnName("res_accion_ultima")
                .HasMaxLength(20)
                .IsRequired(false);

            builder.Property(r => r.ResRowVersion)
                .HasColumnName("res_rowversion")
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.Property(r => r.ResGuid)
                .HasColumnName("res_guid")
                .IsRequired();

            // Relaciones
            builder.HasOne(r => r.Cliente)
                .WithMany(c => c.Reservas)
                .HasForeignKey(r => r.ResIdCliente)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Vehiculo)
                .WithMany(v => v.Reservas)
                .HasForeignKey(r => r.ResIdVehiculo)
                .OnDelete(DeleteBehavior.Restrict);

            // Filtro lógico
            builder.HasQueryFilter(r => !r.ResEsEliminado);
        }
    }
}
