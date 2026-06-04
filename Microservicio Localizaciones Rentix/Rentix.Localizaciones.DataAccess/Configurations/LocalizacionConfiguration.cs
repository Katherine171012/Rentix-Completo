using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rentix.Localizaciones.DataAccess.Entities;
using Rentix.Localizaciones.DataAccess.Extensions;

namespace Rentix.Localizaciones.DataAccess.Configurations;

public class LocalizacionConfiguration : IEntityTypeConfiguration<LocalizacionEntity>
{
    public void Configure(EntityTypeBuilder<LocalizacionEntity> builder)
    {
        builder.ToTable("localizaciones");

        builder.HasKey(l => l.IdLocalizacion);

        builder.Property(l => l.IdLocalizacion).HasColumnName("id_localizacion").ValueGeneratedOnAdd();
        builder.Property(l => l.LocalizacionGuid).HasColumnName("localizacion_guid").IsRequired();
        builder.Property(l => l.CodigoLocalizacion).HasColumnName("codigo_localizacion").HasMaxLength(20).IsRequired();
        builder.Property(l => l.NombreLocalizacion).HasColumnName("nombre_localizacion").HasMaxLength(100).IsRequired();
        builder.Property(l => l.IdCiudad).HasColumnName("id_ciudad").IsRequired();
        builder.Property(l => l.DireccionLocalizacion).HasColumnName("direccion_localizacion").HasMaxLength(200).IsRequired();
        builder.Property(l => l.TelefonoContacto).HasColumnName("telefono_contacto").HasMaxLength(20).IsRequired();
        builder.Property(l => l.CorreoContacto).HasColumnName("correo_contacto").HasMaxLength(120).IsRequired();
        builder.Property(l => l.HorarioAtencion).HasColumnName("horario_atencion").HasMaxLength(120).IsRequired();
        builder.Property(l => l.ZonaHoraria).HasColumnName("zona_horaria").HasMaxLength(50);
        builder.Property(l => l.EstadoLocalizacion).HasColumnName("estado_localizacion").HasMaxLength(3).IsRequired();
        builder.Property(l => l.EsEliminado).HasColumnName("es_eliminado").IsRequired();
        builder.Property(l => l.FechaRegistroUtc).HasColumnName("fecha_registro_utc").IsTimestamptzUtc().IsRequired();
        builder.Property(l => l.CreadoPorUsuario).HasColumnName("creado_por_usuario").HasMaxLength(100).IsRequired();
        builder.Property(l => l.ModificadoPorUsuario).HasColumnName("modificado_por_usuario").HasMaxLength(100);
        builder.Property(l => l.FechaModificacionUtc).HasColumnName("fecha_modificacion_utc").IsTimestamptzUtc();
        builder.Property(l => l.ModificadoDesdeIp).HasColumnName("modificado_desde_ip").HasMaxLength(45);
        builder.Property(l => l.FechaInhabilitacionUtc).HasColumnName("fecha_inhabilitacion_utc").IsTimestamptzUtc();
        builder.Property(l => l.RowVersion).HasColumnName("row_version").IsRequired().HasDefaultValue(1L);
        builder.Property(l => l.OrigenRegistro).HasColumnName("origen_registro").HasMaxLength(20).IsRequired();
        builder.Property(l => l.MotivoInhabilitacion).HasColumnName("motivo_inhabilitacion").HasMaxLength(200);

        builder.HasOne(l => l.Ciudad)
            .WithMany(c => c.Localizaciones)
            .HasForeignKey(l => l.IdCiudad)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(l => l.LocalizacionGuid).IsUnique();
        builder.HasIndex(l => l.CodigoLocalizacion).IsUnique();

        builder.HasQueryFilter(l => !l.EsEliminado);
    }
}
