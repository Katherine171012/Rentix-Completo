using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Configurations
{
    public class CiudadConfiguration : IEntityTypeConfiguration<CiudadEntity>
    {
        public void Configure(EntityTypeBuilder<CiudadEntity> builder)
        {
            builder.ToTable("CIUDADES");

            builder.HasKey(c => c.IdCiudad);

            builder.Property(c => c.IdCiudad)
                .HasColumnName("id_ciudad")
                .ValueGeneratedOnAdd();

            builder.Property(c => c.CiudadGuid)
                .HasColumnName("ciudad_guid")
                .IsRequired();

            builder.Property(c => c.NombreCiudad)
                .HasColumnName("nombre_ciudad")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(c => c.IdPais)
                .HasColumnName("id_pais")
                .IsRequired();

            builder.Property(c => c.EstadoCiudad)
                .HasColumnName("estado_ciudad")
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

            // Relación
            builder.HasOne(c => c.Pais)
                .WithMany(p => p.Ciudades)
                .HasForeignKey(c => c.IdPais)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(c => c.IdPais)
                .HasDatabaseName("IX_CIUDADES_IdPais");

            builder.HasIndex(c => c.CiudadGuid)
                .IsUnique()
                .HasDatabaseName("UQ_CIUDADES_GUID");

            builder.HasQueryFilter(c => !c.EsEliminado);
        }
    }
}
