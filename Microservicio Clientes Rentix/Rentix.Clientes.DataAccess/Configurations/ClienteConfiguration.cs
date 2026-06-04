using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rentix.Clientes.DataAccess.Constants;
using Rentix.Clientes.DataAccess.Entities;
using Rentix.Clientes.DataAccess.Extensions;

namespace Rentix.Clientes.DataAccess.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<ClienteEntity>
{
    public void Configure(EntityTypeBuilder<ClienteEntity> builder)
    {
        builder.ToTable("clientes");

        builder.HasKey(c => c.IdCliente);
        builder.Property(c => c.IdCliente).HasColumnName("id_cliente");
        builder.Property(c => c.ClienteGuid).HasColumnName("cliente_guid").IsRequired();
        builder.Property(c => c.TipoIdentificacion).HasColumnName("tipo_identificacion").HasMaxLength(20).IsRequired();
        builder.Property(c => c.NumeroIdentificacion).HasColumnName("numero_identificacion").HasMaxLength(30).IsRequired();
        builder.Property(c => c.RazonSocial).HasColumnName("razon_social").HasMaxLength(200);
        builder.Property(c => c.EsEliminado).HasColumnName("es_eliminado").IsRequired();
        builder.Property(c => c.FechaRegistroUtc).HasColumnName("fecha_registro_utc").IsTimestamptzUtc().IsRequired();
        builder.Property(c => c.CreadoPorUsuario).HasColumnName("creado_por_usuario").HasMaxLength(100).IsRequired();
        builder.Property(c => c.ModificadoPorUsuario).HasColumnName("modificado_por_usuario").HasMaxLength(100);
        builder.Property(c => c.FechaModificacionUtc).HasColumnName("fecha_modificacion_utc").IsTimestamptzUtc();
        builder.Property(c => c.FechaInhabilitacionUtc).HasColumnName("fecha_inhabilitacion_utc").IsTimestamptzUtc();
        builder.Property(c => c.Nombres).HasColumnName("nombres").HasMaxLength(160).IsRequired();
        builder.Property(c => c.Apellidos).HasColumnName("apellidos").HasMaxLength(160);
        builder.Property(c => c.Correo).HasColumnName("correo").HasMaxLength(150).IsRequired();
        builder.Property(c => c.Telefono).HasColumnName("telefono").HasMaxLength(30).IsRequired();
        builder.Property(c => c.Direccion).HasColumnName("direccion").HasMaxLength(250).IsRequired();
        builder.Property(c => c.Estado).HasColumnName("estado").HasMaxLength(3).IsRequired()
            .HasDefaultValue(ClienteEstados.Activo);
        builder.Property(c => c.ModificacionIp).HasColumnName("modificacion_ip").HasMaxLength(45);
        builder.Property(c => c.ServicioOrigen).HasColumnName("servicio_origen").HasMaxLength(50).IsRequired();
        builder.Property(c => c.RowVersion).HasColumnName("row_version").IsConcurrencyToken().IsRequired();
        builder.Property(c => c.MotivoInhabilitacion).HasColumnName("motivo_inhabilitacion").HasMaxLength(250);

        builder.HasQueryFilter(c => !c.EsEliminado);
    }
}
