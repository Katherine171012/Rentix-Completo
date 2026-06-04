using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rentix.Catalogo.DataAccess.Constants;
using Rentix.Catalogo.DataAccess.Entities;
using Rentix.Catalogo.DataAccess.Extensions;

namespace Rentix.Catalogo.DataAccess.Configurations;

public class MarcaVehiculoConfiguration : IEntityTypeConfiguration<MarcaVehiculoEntity>
{
    public void Configure(EntityTypeBuilder<MarcaVehiculoEntity> builder)
    {
        builder.ToTable("marca_vehiculos");

        builder.HasKey(m => m.IdMarca);
        builder.Property(m => m.IdMarca).HasColumnName("id_marca_vehiculo");
        builder.Property(m => m.MarcaGuid).HasColumnName("marca_vehiculo_guid").IsRequired();
        builder.Property(m => m.CodigoMarca).HasColumnName("codigo_marca_vehiculo").HasMaxLength(20).IsRequired();
        builder.Property(m => m.NombreMarca).HasColumnName("nombre_marca_vehiculo").HasMaxLength(100).IsRequired();
        builder.Property(m => m.DescripcionMarca).HasColumnName("descripcion_marca_vehiculo").HasMaxLength(250);
        builder.Property(m => m.EstadoMarca).HasColumnName("estado_marca_vehiculo").HasMaxLength(3).IsRequired()
            .HasDefaultValue(CatalogoEstados.Activo);
        builder.Property(m => m.EsEliminado).HasColumnName("es_eliminado").IsRequired().HasDefaultValue(false);
        builder.Property(m => m.FechaRegistroUtc).HasColumnName("fecha_registro_utc").IsTimestamptzUtc().IsRequired();
        builder.Property(m => m.CreadoPorUsuario).HasColumnName("creado_por_usuario").HasMaxLength(100).IsRequired();
        builder.Property(m => m.ModificadoPorUsuario).HasColumnName("modificado_por_usuario").HasMaxLength(100);
        builder.Property(m => m.FechaModificacionUtc).HasColumnName("fecha_modificacion_utc").IsTimestamptzUtc();
        builder.Property(m => m.ModificadoDesdeIp).HasColumnName("modificado_desde_ip").HasMaxLength(45);
        builder.Property(m => m.FechaInhabilitacionUtc).HasColumnName("fecha_inhabilitacion_utc").IsTimestamptzUtc();
        builder.Property(m => m.OrigenRegistro).HasColumnName("origen_registro").HasMaxLength(20).IsRequired();
        builder.Property(m => m.MotivoInhabilitacion).HasColumnName("motivo_inhabilitacion").HasMaxLength(200);
        builder.Property(m => m.RowVersion).HasColumnName("row_version").IsConcurrencyToken().IsRequired();

        builder.HasQueryFilter(m => !m.EsEliminado);
    }
}
