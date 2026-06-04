using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Mappers
{
    public static class ClienteDataMapper
    {
        public static ClienteDataModel ToDataModel(ClienteEntity entity) => new()
        {
            IdCliente = entity.IdCliente,
            CliGuid = entity.CliGuid,
            CliNombres = entity.CliNombres,
            CliApellidos = entity.CliApellidos,
            CliRazonSocial = entity.CliRazonSocial,
            CliTipoIdentificacion = entity.CliTipoIdentificacion,
            CliNumeroIdentificacion = entity.CliNumeroIdentificacion,
            CliCorreoElectronico = entity.CliCorreoElectronico,
            CliTelefono = entity.CliTelefono,
            CliDireccion = entity.CliDireccion,
            CliEsPersonaJuridica = entity.CliEsPersonaJuridica,
            CliEstado = entity.CliEstado,
            CliEsEliminado = entity.CliEsEliminado,
            CliFechaRegistroUtc = entity.CliFechaRegistroUtc,
            CliCreadoPorUsuario = entity.CliCreadoPorUsuario,
            CliModificadoPorUsuario = entity.CliModificadoPorUsuario,
            CliFechaModificacionUtc = entity.CliFechaModificacionUtc,
            CliModificadoDesde = entity.CliModificadoDesde,
            CliAccionUltima = entity.CliAccionUltima
        };

        public static ClienteEntity ToEntity(ClienteDataModel model) => new()
        {
            IdCliente = model.IdCliente,
            CliGuid = model.CliGuid,
            CliNombres = model.CliNombres,
            CliApellidos = model.CliApellidos,
            CliRazonSocial = model.CliRazonSocial,
            CliTipoIdentificacion = model.CliTipoIdentificacion,
            CliNumeroIdentificacion = model.CliNumeroIdentificacion,
            CliCorreoElectronico = model.CliCorreoElectronico,
            CliTelefono = model.CliTelefono,
            CliDireccion = model.CliDireccion,
            CliEsPersonaJuridica = model.CliEsPersonaJuridica,
            CliEstado = model.CliEstado,
            CliEsEliminado = model.CliEsEliminado,
            CliFechaRegistroUtc = model.CliFechaRegistroUtc,
            CliCreadoPorUsuario = model.CliCreadoPorUsuario,
            CliModificadoPorUsuario = model.CliModificadoPorUsuario,
            CliFechaModificacionUtc = model.CliFechaModificacionUtc,
            CliModificadoDesde = model.CliModificadoDesde,
            CliAccionUltima = model.CliAccionUltima
        };
    }
}
