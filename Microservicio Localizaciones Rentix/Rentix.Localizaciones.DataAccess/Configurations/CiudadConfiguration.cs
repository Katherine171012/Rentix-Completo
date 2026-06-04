using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rentix.Localizaciones.DataAccess.Constants;
using Rentix.Localizaciones.DataAccess.Entities;
using Rentix.Localizaciones.DataAccess.Extensions;

namespace Rentix.Localizaciones.DataAccess.Configurations;

public class CiudadConfiguration : IEntityTypeConfiguration<CiudadEntity>
{
    public void Configure(EntityTypeBuilder<CiudadEntity> builder)
    {
        builder.ToTable("ciudades");

        builder.HasKey(c => c.IdCiudad);

        builder.Property(c => c.IdCiudad).HasColumnName("id_ciudad").ValueGeneratedOnAdd();
        builder.Property(c => c.IdPais).HasColumnName("id_pais").IsRequired();
        builder.Property(c => c.CiudadGuid).HasColumnName("ciudad_guid").IsRequired();
        builder.Property(c => c.NombreCiudad).HasColumnName("nombre_ciudad").HasMaxLength(100).IsRequired();
        builder.Property(c => c.EstadoCiudad).HasColumnName("estado_ciudad").HasMaxLength(3).IsRequired()
            .HasDefaultValue(CatalogoEstados.Activo);
        builder.Property(c => c.EsEliminado).HasColumnName("es_eliminado").IsRequired().HasDefaultValue(false);
        builder.Property(c => c.FechaRegistroUtc).HasColumnName("fecha_registro_utc").IsTimestamptzUtc().IsRequired();
        builder.Property(c => c.CreadoPorUsuario).HasColumnName("creado_por_usuario").HasMaxLength(100).IsRequired();
        builder.Property(c => c.ModificadoPorUsuario).HasColumnName("modificado_por_usuario").HasMaxLength(100);
        builder.Property(c => c.FechaModificacionUtc).HasColumnName("fecha_modificacion_utc").IsTimestamptzUtc();
        builder.Property(c => c.ModificadoDesdeIp).HasColumnName("modificado_desde_ip").HasMaxLength(45);
        builder.Property(c => c.FechaInhabilitacionUtc).HasColumnName("fecha_inhabilitacion_utc").IsTimestamptzUtc();
        builder.Property(c => c.RowVersion).HasColumnName("row_version").IsRequired().HasDefaultValue(1L);
        builder.Property(c => c.OrigenRegistro).HasColumnName("origen_registro").HasMaxLength(20).IsRequired();
        builder.Property(c => c.MotivoInhabilitacion).HasColumnName("motivo_inhabilitacion").HasMaxLength(200);

        builder.HasOne(c => c.Pais)
            .WithMany(p => p.Ciudades)
            .HasForeignKey(c => c.IdPais)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(c => c.CiudadGuid).IsUnique();

        builder.HasQueryFilter(c => !c.EsEliminado);
    }
}
