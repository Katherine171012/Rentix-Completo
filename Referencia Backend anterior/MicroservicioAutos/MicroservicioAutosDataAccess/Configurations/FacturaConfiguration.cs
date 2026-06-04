using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Configurations
{
    public class FacturaConfiguration : IEntityTypeConfiguration<FacturaEntity>
    {
        public void Configure(EntityTypeBuilder<FacturaEntity> builder)
        {
            builder.ToTable("FACTURA");

            builder.HasKey(f => f.IdFactura);

            builder.Property(f => f.IdFactura)
                .HasColumnName("id_factura")
                .ValueGeneratedOnAdd();

            builder.Property(f => f.FacIdReserva)
                .HasColumnName("fac_id_reserva")
                .IsRequired();

            builder.Property(f => f.FacIdCliente)
                .HasColumnName("fac_id_cliente")
                .IsRequired();

            builder.Property(f => f.FacNumero)
                .HasColumnName("fac_numero")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(f => f.FacFechaEmisionUtc)
                .HasColumnName("fac_fecha_emision_utc")
                .IsRequired();

            builder.Property(f => f.FacSubtotal)
                .HasColumnName("fac_subtotal")
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            builder.Property(f => f.FacImpuesto)
                .HasColumnName("fac_impuesto")
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            builder.Property(f => f.FacTotal)
                .HasColumnName("fac_total")
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            builder.Property(f => f.FacEstado)
                .HasColumnName("fac_estado")
                .HasMaxLength(10)
                .IsRequired();

            builder.Property(f => f.FacFechaEliminacionUtc)
                .HasColumnName("fac_fecha_eliminacion_utc")
                .IsRequired(false);

            builder.Property(f => f.FacEsEliminado)
                .HasColumnName("fac_es_eliminado")
                .IsRequired();

            builder.Property(f => f.FacCreadoPorUsuario)
                .HasColumnName("fac_creado_por_usuario")
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(f => f.FacFechaRegistroUtc)
                .HasColumnName("fac_fecha_registro_utc")
                .IsRequired();

            builder.Property(f => f.FacModificadoPorUsuario)
                .HasColumnName("fac_modificado_por_usuario")
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(f => f.FacFechaModificacionUtc)
                .HasColumnName("fac_fecha_modificacion_utc")
                .IsRequired(false);

            builder.Property(f => f.FacModificadoDesde)
                .HasColumnName("fac_modificado_desde")
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(f => f.FacAccionUltima)
                .HasColumnName("fac_accion_ultima")
                .HasMaxLength(20)
                .IsRequired(false);

            builder.Property(f => f.FacRowVersion)
                .HasColumnName("fac_rowversion")
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.Property(f => f.FacGuid)
                .HasColumnName("fac_guid")
                .IsRequired();

            // Relaciones
            builder.HasOne(f => f.Reserva)
                .WithMany(r => r.Facturas)
                .HasForeignKey(f => f.FacIdReserva)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(f => f.Cliente)
                .WithMany(c => c.Facturas)
                .HasForeignKey(f => f.FacIdCliente)
                .OnDelete(DeleteBehavior.Restrict);

            // Índices
            builder.HasIndex(f => f.FacNumero)
                .IsUnique()
                .HasDatabaseName("UQ_FACTURA_NUMERO");

            builder.HasIndex(f => f.FacGuid)
                .IsUnique()
                .HasDatabaseName("IX_FACTURA_Guid");

            // Filtro lógico
            builder.HasQueryFilter(f => !f.FacEsEliminado);
        }
    }
}
