using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Configurations
{
    public class MarcaVehiculoConfiguration : IEntityTypeConfiguration<MarcaVehiculoEntity>
    {
        public void Configure(EntityTypeBuilder<MarcaVehiculoEntity> builder)
        {
            builder.ToTable("MARCA_VEHICULOS");

            builder.HasKey(m => m.IdMarca);

            builder.Property(m => m.IdMarca)
                .HasColumnName("id_marca")
                .ValueGeneratedOnAdd();

            builder.Property(m => m.MarcaGuid)
                .HasColumnName("marca_guid")
                .IsRequired();

            builder.Property(m => m.NombreMarca)
                .HasColumnName("nombre_marca")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(m => m.EstadoMarca)
                .HasColumnName("estado_marca")
                .HasMaxLength(3)
                .IsRequired()
                .HasDefaultValue(CatalogoEstados.Activo);

            builder.Property(m => m.EsEliminado)
                .HasColumnName("es_eliminado")
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(m => m.FechaRegistroUtc)
                .HasColumnName("fecha_registro_utc")
                .IsRequired();

            builder.Property(m => m.CreadoPorUsuario)
                .HasColumnName("creado_por_usuario")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(m => m.FechaModificacionUtc)
                .HasColumnName("fecha_modificacion_utc")
                .IsRequired(false);

            builder.Property(m => m.ModificadoPorUsuario)
                .HasColumnName("modificado_por_usuario")
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(m => m.RowVersion)
                .HasColumnName("row_version")
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.HasIndex(m => m.MarcaGuid)
                .IsUnique()
                .HasDatabaseName("UQ_MARCA_VEHICULOS_GUID");

            builder.HasQueryFilter(m => !m.EsEliminado);
        }
    }
}
