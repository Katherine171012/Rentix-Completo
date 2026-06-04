using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Configurations
{
    public class CategoriaVehiculoConfiguration : IEntityTypeConfiguration<CategoriaVehiculoEntity>
    {
        public void Configure(EntityTypeBuilder<CategoriaVehiculoEntity> builder)
        {
            builder.ToTable("CATEGORIA_VEHICULOS");

            builder.HasKey(c => c.IdCategoria);

            builder.Property(c => c.IdCategoria)
                .HasColumnName("id_categoria")
                .ValueGeneratedOnAdd();

            builder.Property(c => c.CategoriaGuid)
                .HasColumnName("categoria_guid")
                .IsRequired();

            builder.Property(c => c.NombreCategoria)
                .HasColumnName("nombre_categoria")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(c => c.DescripcionCategoria)
                .HasColumnName("descripcion_categoria")
                .HasMaxLength(250)
                .IsRequired(false);

            builder.Property(c => c.EstadoCategoria)
                .HasColumnName("estado_categoria")
                .HasMaxLength(3)
                .IsRequired()
                .HasDefaultValue(CatalogoEstados.Activo);

            builder.Property(c => c.EsEliminado)
                .HasColumnName("es_eliminado")
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(c => c.FechaRegistroUtc)
                .HasColumnName("fecha_registro_utc")
                .IsRequired();

            builder.Property(c => c.CreadoPorUsuario)
                .HasColumnName("creado_por_usuario")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(c => c.FechaModificacionUtc)
                .HasColumnName("fecha_modificacion_utc")
                .IsRequired(false);

            builder.Property(c => c.ModificadoPorUsuario)
                .HasColumnName("modificado_por_usuario")
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(c => c.RowVersion)
                .HasColumnName("row_version")
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.HasIndex(c => c.CategoriaGuid)
                .IsUnique()
                .HasDatabaseName("UQ_CATEGORIA_VEHICULOS_GUID");

            builder.HasQueryFilter(c => !c.EsEliminado);
        }
    }
}
