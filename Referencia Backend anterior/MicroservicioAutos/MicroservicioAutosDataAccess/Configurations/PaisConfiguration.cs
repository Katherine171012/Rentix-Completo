using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Configurations
{
    public class PaisConfiguration : IEntityTypeConfiguration<PaisEntity>
    {
        public void Configure(EntityTypeBuilder<PaisEntity> builder)
        {
            builder.ToTable("PAIS");

            builder.HasKey(p => p.IdPais);

            builder.Property(p => p.IdPais)
                .HasColumnName("id_pais")
                .ValueGeneratedOnAdd();

            builder.Property(p => p.PaisGuid)
                .HasColumnName("pais_guid")
                .IsRequired();

            builder.Property(p => p.NombrePais)
                .HasColumnName("nombre_pais")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(p => p.EstadoPais)
                .HasColumnName("estado_pais")
                .HasMaxLength(3)
                .IsRequired()
                .HasDefaultValue(CatalogoEstados.Activo);

            builder.Property(p => p.EsEliminado)
                .HasColumnName("es_eliminado")
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(p => p.FechaRegistroUtc)
                .HasColumnName("fecha_registro_utc")
                .IsRequired();

            builder.Property(p => p.CreadoPorUsuario)
                .HasColumnName("creado_por_usuario")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(p => p.FechaModificacionUtc)
                .HasColumnName("fecha_modificacion_utc")
                .IsRequired(false);

            builder.Property(p => p.ModificadoPorUsuario)
                .HasColumnName("modificado_por_usuario")
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(p => p.RowVersion)
                .HasColumnName("row_version")
                .IsRowVersion()
                .IsConcurrencyToken();

            // Relación
            builder.HasMany(p => p.Ciudades)
                .WithOne(c => c.Pais)
                .HasForeignKey(c => c.IdPais)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(p => p.PaisGuid)
                .IsUnique()
                .HasDatabaseName("UQ_PAIS_GUID");

            builder.HasQueryFilter(p => !p.EsEliminado);
        }
    }
}
