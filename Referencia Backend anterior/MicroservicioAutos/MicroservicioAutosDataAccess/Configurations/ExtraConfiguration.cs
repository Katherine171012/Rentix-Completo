using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Configurations
{
    public class ExtraConfiguration : IEntityTypeConfiguration<ExtraEntity>
    {
        public void Configure(EntityTypeBuilder<ExtraEntity> builder)
        {
            builder.ToTable("EXTRAS");

            builder.HasKey(e => e.IdExtra);

            builder.Property(e => e.IdExtra)
                .HasColumnName("id_extra")
                .ValueGeneratedOnAdd();

            builder.Property(e => e.ExtraGuid)
                .HasColumnName("extra_guid")
                .IsRequired();

            builder.Property(e => e.CodigoExtra)
                .HasColumnName("codigo_extra")
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(e => e.NombreExtra)
                .HasColumnName("nombre_extra")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(e => e.DescripcionExtra)
                .HasColumnName("descripcion_extra")
                .HasMaxLength(250)
                .IsRequired();

            builder.Property(e => e.ValorFijo)
                .HasColumnName("valor_fijo")
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            builder.Property(e => e.EstadoExtra)
                .HasColumnName("estado_extra")
                .HasMaxLength(3)
                .IsRequired();

            builder.Property(e => e.EsEliminado)
                .HasColumnName("es_eliminado")
                .IsRequired();

            builder.Property(e => e.FechaRegistroUtc)
                .HasColumnName("fecha_registro_utc")
                .IsRequired();

            builder.Property(e => e.CreadoPorUsuario)
                .HasColumnName("creado_por_usuario")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(e => e.RowVersion)
                .HasColumnName("row_version")
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.Property(e => e.OrigenRegistro)
                .HasColumnName("origen_registro")
                .HasMaxLength(20)
                .IsRequired();

            // Índices
            builder.HasIndex(e => e.ExtraGuid)
                .IsUnique()
                .HasDatabaseName("UQ_EXTRAS_GUID");

            builder.HasIndex(e => e.CodigoExtra)
                .IsUnique()
                .HasDatabaseName("UQ_EXTRAS_CODIGO");

            // Filtro lógico
            builder.HasQueryFilter(e => !e.EsEliminado);
        }
    }
}
