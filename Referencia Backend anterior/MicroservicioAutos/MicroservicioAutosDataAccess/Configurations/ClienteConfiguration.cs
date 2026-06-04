using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Configurations
{
    public class ClienteConfiguration : IEntityTypeConfiguration<ClienteEntity>
    {
        public void Configure(EntityTypeBuilder<ClienteEntity> builder)
        {
            builder.ToTable("cliente");

            builder.HasKey(c => c.IdCliente);

            builder.Property(c => c.IdCliente)
                .HasColumnName("id_cliente")
                .ValueGeneratedOnAdd();

            builder.Property(c => c.CliNombres)
                .HasColumnName("cli_nombres")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(c => c.CliApellidos)
                .HasColumnName("cli_apellidos")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(c => c.CliRazonSocial)
                .HasColumnName("cli_razon_social")
                .HasMaxLength(150)
                .IsRequired(false);

            builder.Property(c => c.CliTipoIdentificacion)
                .HasColumnName("cli_tipo_identificacion")
                .HasMaxLength(10)
                .IsRequired();

            builder.Property(c => c.CliNumeroIdentificacion)
                .HasColumnName("cli_numero_identificacion")
                .HasMaxLength(13)
                .IsRequired();

            builder.Property(c => c.CliCorreoElectronico)
                .HasColumnName("cli_correo_electronico")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(c => c.CliTelefono)
                .HasColumnName("cli_telefono")
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(c => c.CliDireccion)
                .HasColumnName("cli_direccion")
                .HasMaxLength(150)
                .IsRequired(false);

            builder.Property(c => c.CliEsPersonaJuridica)
                .HasColumnName("cli_es_persona_juridica")
                .IsRequired();

            builder.Property(c => c.CliEstado)
                .HasColumnName("cli_estado")
                .HasMaxLength(10)
                .IsRequired();

            builder.Property(c => c.CliFechaActivacionUtc)
                .HasColumnName("cli_fecha_activacion_utc")
                .IsRequired(false);

            builder.Property(c => c.CliFechaInactivacionUtc)
                .HasColumnName("cli_fecha_inactivacion_utc")
                .IsRequired(false);

            builder.Property(c => c.CliFechaEliminacionUtc)
                .HasColumnName("cli_fecha_eliminacion_utc")
                .IsRequired(false);

            builder.Property(c => c.CliEsEliminado)
                .HasColumnName("cli_es_eliminado")
                .IsRequired();

            builder.Property(c => c.CliCreadoPorUsuario)
                .HasColumnName("cli_creado_por_usuario")
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(c => c.CliFechaRegistroUtc)
                .HasColumnName("cli_fecha_registro_utc")
                .IsRequired();

            builder.Property(c => c.CliModificadoPorUsuario)
                .HasColumnName("cli_modificado_por_usuario")
                .HasMaxLength(50)
                .IsRequired(false);

            builder.Property(c => c.CliFechaModificacionUtc)
                .HasColumnName("cli_fecha_modificacion_utc")
                .IsRequired(false);

            builder.Property(c => c.CliModificadoDesde)
                .HasColumnName("cli_modificado_desde")
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(c => c.CliAccionUltima)
                .HasColumnName("cli_accion_ultima")
                .HasMaxLength(20)
                .IsRequired(false);

            builder.Property(c => c.CliRowVersion)
                .HasColumnName("cli_rowversion")
                .IsRowVersion()
                .IsConcurrencyToken();

            builder.Property(c => c.CliGuid)
                .HasColumnName("cli_guid")
                .IsRequired();

            // Índices
            builder.HasIndex(c => c.CliNumeroIdentificacion)
                .IsUnique()
                .HasDatabaseName("uq_cliente_numero_identificacion");

            builder.HasIndex(c => c.CliGuid)
                .IsUnique()
                .HasDatabaseName("IX_Cliente_Guid");

            // Filtro lógico
            builder.HasQueryFilter(c => !c.CliEsEliminado);
        }
    }
}
