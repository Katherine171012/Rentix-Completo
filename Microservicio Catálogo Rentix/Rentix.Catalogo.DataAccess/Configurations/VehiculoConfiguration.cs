using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rentix.Catalogo.DataAccess.Entities;
using Rentix.Catalogo.DataAccess.Extensions;

namespace Rentix.Catalogo.DataAccess.Configurations;

public class VehiculoConfiguration : IEntityTypeConfiguration<VehiculoEntity>
{
    public void Configure(EntityTypeBuilder<VehiculoEntity> builder)
    {
        builder.ToTable("vehiculos");

        builder.HasKey(v => v.IdVehiculo);
        builder.Property(v => v.IdVehiculo).HasColumnName("id_vehiculo");
        builder.Property(v => v.VehiculoGuid).HasColumnName("vehiculo_guid").IsRequired();
        builder.Property(v => v.CodigoInternoVehiculo).HasColumnName("codigo_interno_vehiculo").HasMaxLength(20).IsRequired();
        builder.Property(v => v.PlacaVehiculo).HasColumnName("placa_vehiculo").HasMaxLength(15).IsRequired();
        builder.Property(v => v.ModeloVehiculo).HasColumnName("modelo_vehiculo").HasMaxLength(50).IsRequired();
        builder.Property(v => v.AnioFabricacion).HasColumnName("anio_fabricacion").IsRequired();
        builder.Property(v => v.ColorVehiculo).HasColumnName("color_vehiculo").HasMaxLength(30).IsRequired();
        builder.Property(v => v.TipoCombustible).HasColumnName("tipo_combustible").HasMaxLength(20).IsRequired();
        builder.Property(v => v.TipoTransmision).HasColumnName("tipo_transmision").HasMaxLength(20).IsRequired();
        builder.Property(v => v.CapacidadPasajeros).HasColumnName("capacidad_pasajeros").IsRequired();
        builder.Property(v => v.CapacidadMaletas).HasColumnName("capacidad_maletas").IsRequired();
        builder.Property(v => v.NumeroPuertas).HasColumnName("numero_puertas").IsRequired();
        builder.Property(v => v.LocalizacionActual).HasColumnName("localizacion_actual").IsRequired();
        builder.Property(v => v.PrecioBaseDia).HasColumnName("precio_base_dia").HasColumnType("numeric(10,2)").IsRequired();
        builder.Property(v => v.KilometrajeActual).HasColumnName("kilometraje_actual").IsRequired();
        builder.Property(v => v.ObservacionesGenerales).HasColumnName("observaciones_generales").HasMaxLength(300);
        builder.Property(v => v.ImagenReferencialUrl).HasColumnName("imagen_referencial_url").HasMaxLength(300);
        builder.Property(v => v.EstadoVehiculo).HasColumnName("estado_vehiculo").HasMaxLength(3).IsRequired();
        builder.Property(v => v.EsEliminado).HasColumnName("es_eliminado").IsRequired();
        builder.Property(v => v.OrigenRegistro).HasColumnName("origen_registro").HasMaxLength(20).IsRequired();
        builder.Property(v => v.FechaRegistroUtc).HasColumnName("fecha_registro_utc").IsTimestamptzUtc().IsRequired();
        builder.Property(v => v.CreadoPorUsuario).HasColumnName("creado_por_usuario").HasMaxLength(100).IsRequired();
        builder.Property(v => v.ModificadoPorUsuario).HasColumnName("modificado_por_usuario").HasMaxLength(100);
        builder.Property(v => v.FechaModificacionUtc).HasColumnName("fecha_modificacion_utc").IsTimestamptzUtc();
        builder.Property(v => v.ModificadoDesdeIp).HasColumnName("modificado_desde_ip").HasMaxLength(45);
        builder.Property(v => v.FechaInhabilitacionUtc).HasColumnName("fecha_inhabilitacion_utc").IsTimestamptzUtc();
        builder.Property(v => v.MotivoInhabilitacion).HasColumnName("motivo_inhabilitacion").HasMaxLength(200);
        builder.Property(v => v.RowVersion).HasColumnName("row_version").IsConcurrencyToken().IsRequired();

        builder.Property(v => v.IdMarca).HasColumnName("id_marca_vehiculo").IsRequired();
        builder.Property(v => v.IdCategoria).HasColumnName("id_categoria_vehiculo").IsRequired();

        builder.HasOne(v => v.Marca)
            .WithMany(m => m.Vehiculos)
            .HasForeignKey(v => v.IdMarca)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(v => v.Categoria)
            .WithMany(c => c.Vehiculos)
            .HasForeignKey(v => v.IdCategoria)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(v => !v.EsEliminado);
    }
}
