using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Configurations
{
    public class VehiculoConfiguration : IEntityTypeConfiguration<VehiculoEntity>
    {
        public void Configure(EntityTypeBuilder<VehiculoEntity> builder)
        {
            builder.ToTable("VEHICULOS");

            builder.HasKey(v => v.IdVehiculo);

            builder.Property(v => v.IdVehiculo)
                .HasColumnName("id_vehiculo")
                .ValueGeneratedOnAdd();

            builder.Property(v => v.VehiculoGuid)
                .HasColumnName("vehiculo_guid")
                .IsRequired();

            builder.Property(v => v.CodigoInternoVehiculo)
                .HasColumnName("codigo_interno_vehiculo")
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(v => v.PlacaVehiculo)
                .HasColumnName("placa_vehiculo")
                .HasMaxLength(15)
                .IsRequired();

            builder.Property(v => v.ImagenVehiculo)
                .HasColumnName("imagen_vehiculo")
                .HasMaxLength(255);

            builder.Property(v => v.IdMarca)
                .HasColumnName("id_marca")
                .IsRequired();

            builder.Property(v => v.IdCategoria)
                .HasColumnName("id_categoria")
                .IsRequired();

            builder.Property(v => v.LocalizacionActual)
                .HasColumnName("localizacion_actual")
                .IsRequired();

            builder.Property(v => v.ModeloVehiculo)
                .HasColumnName("modelo_vehiculo")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(v => v.AñoFabricacion)
                .HasColumnName("anio_fabricacion")
                .IsRequired();

            builder.Property(v => v.ColorVehiculo)
                .HasColumnName("color_vehiculo")
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(v => v.TipoCombustible)
                .HasColumnName("tipo_combustible")
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(v => v.TipoTransmision)
                .HasColumnName("tipo_transmision")
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(v => v.CapacidadPasajeros)
                .HasColumnName("capacidad_pasajeros")
                .IsRequired();

            builder.Property(v => v.CapacidadMaletas)
                .HasColumnName("capacidad_maletas")
                .IsRequired();

            builder.Property(v => v.NumeroPuertas)
                .HasColumnName("numero_puertas")
                .IsRequired();

            builder.Property(v => v.PrecioBaseDia)
                .HasColumnName("precio_base_dia")
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            builder.Property(v => v.KilometrajeActual)
                .HasColumnName("kilometraje_actual")
                .IsRequired();

            builder.Property(v => v.EstadoVehiculo)
                .HasColumnName("estado_vehiculo")
                .HasMaxLength(3)
                .IsRequired();

            builder.Property(v => v.EsEliminado)
                .HasColumnName("es_eliminado")
                .IsRequired();

            builder.Property(v => v.FechaRegistroUtc)
                .HasColumnName("fecha_registro_utc")
                .IsRequired();

            builder.Property(v => v.CreadoPorUsuario)
                .HasColumnName("creado_por_usuario")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(v => v.RowVersion)
                .HasColumnName("row_version")
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.Property(v => v.OrigenRegistro)
                .HasColumnName("origen_registro")
                .HasMaxLength(20)
                .IsRequired();

            // Relaciones
            builder.HasOne(v => v.Marca)
                .WithMany(m => m.Vehiculos)
                .HasForeignKey(v => v.IdMarca)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(v => v.Categoria)
                .WithMany(c => c.Vehiculos)
                .HasForeignKey(v => v.IdCategoria)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(v => v.Localizacion)
                .WithMany(l => l.Vehiculos)
                .HasForeignKey(v => v.LocalizacionActual)
                .OnDelete(DeleteBehavior.Restrict);

            // Índices
            builder.HasIndex(v => v.VehiculoGuid)
                .IsUnique()
                .HasDatabaseName("UQ_VEHICULOS_GUID");

            builder.HasIndex(v => v.CodigoInternoVehiculo)
                .IsUnique()
                .HasDatabaseName("UQ_VEHICULOS_CODIGO");

            builder.HasIndex(v => v.PlacaVehiculo)
                .IsUnique()
                .HasDatabaseName("UQ_VEHICULOS_PLACA");

            // Filtro lógico
            builder.HasQueryFilter(v => !v.EsEliminado);
        }
    }
}
