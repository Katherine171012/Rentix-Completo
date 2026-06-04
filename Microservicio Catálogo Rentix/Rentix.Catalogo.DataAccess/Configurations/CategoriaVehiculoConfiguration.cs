using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rentix.Catalogo.DataAccess.Constants;
using Rentix.Catalogo.DataAccess.Entities;
using Rentix.Catalogo.DataAccess.Extensions;

namespace Rentix.Catalogo.DataAccess.Configurations;

public class CategoriaVehiculoConfiguration : IEntityTypeConfiguration<CategoriaVehiculoEntity>
{
    public void Configure(EntityTypeBuilder<CategoriaVehiculoEntity> builder)
    {
        builder.ToTable("categoria_vehiculos");

        builder.HasKey(c => c.IdCategoria);
        builder.Property(c => c.IdCategoria).HasColumnName("id_categoria_vehiculo");
        builder.Property(c => c.CategoriaGuid).HasColumnName("categoria_vehiculo_guid").IsRequired();
        builder.Property(c => c.CodigoCategoria).HasColumnName("codigo_categoria_vehiculo").HasMaxLength(20).IsRequired();
        builder.Property(c => c.NombreCategoria).HasColumnName("nombre_categoria_vehiculo").HasMaxLength(100).IsRequired();
        builder.Property(c => c.DescripcionCategoria).HasColumnName("descripcion_categoria_vehiculo").HasMaxLength(250);
        builder.Property(c => c.EstadoCategoria).HasColumnName("estado_categoria_vehiculo").HasMaxLength(3).IsRequired()
            .HasDefaultValue(CatalogoEstados.Activo);
        builder.Property(c => c.EsEliminado).HasColumnName("es_eliminado").IsRequired().HasDefaultValue(false);
        builder.Property(c => c.FechaRegistroUtc).HasColumnName("fecha_registro_utc").IsTimestamptzUtc().IsRequired();
        builder.Property(c => c.CreadoPorUsuario).HasColumnName("creado_por_usuario").HasMaxLength(100).IsRequired();
        builder.Property(c => c.ModificadoPorUsuario).HasColumnName("modificado_por_usuario").HasMaxLength(100);
        builder.Property(c => c.FechaModificacionUtc).HasColumnName("fecha_modificacion_utc").IsTimestamptzUtc();
        builder.Property(c => c.ModificadoDesdeIp).HasColumnName("modificado_desde_ip").HasMaxLength(45);
        builder.Property(c => c.FechaInhabilitacionUtc).HasColumnName("fecha_inhabilitacion_utc").IsTimestamptzUtc();
        builder.Property(c => c.OrigenRegistro).HasColumnName("origen_registro").HasMaxLength(20).IsRequired();
        builder.Property(c => c.MotivoInhabilitacion).HasColumnName("motivo_inhabilitacion").HasMaxLength(200);
        builder.Property(c => c.RowVersion).HasColumnName("row_version").IsConcurrencyToken().IsRequired();

        builder.HasQueryFilter(c => !c.EsEliminado);
    }
}
