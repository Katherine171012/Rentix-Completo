using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Mappers
{
    public static class UsuarioDataMapper
    {
        public static UsuarioDataModel ToDataModel(UsuarioAppEntity entity) => new()
        {
            IdUsuario = entity.IdUsuario,
            IdCliente = entity.IdCliente,
            UsuarioGuid = entity.UsuarioGuid,
            Username = entity.Username,
            Correo = entity.Correo,
            PasswordHash = entity.PasswordHash,
            PasswordSalt = entity.PasswordSalt,
            EstadoUsuario = entity.EstadoUsuario,
            EsEliminado = entity.EsEliminado,
            Activo = entity.Activo,
            FechaRegistroUtc = entity.FechaRegistroUtc,
            CreadoPorUsuario = entity.CreadoPorUsuario,
            ModificadoPorUsuario = entity.ModificadoPorUsuario,
            FechaModificacionUtc = entity.FechaModificacionUtc
        };

        public static UsuarioAppEntity ToEntity(UsuarioDataModel model) => new()
        {
            IdUsuario = model.IdUsuario,
            IdCliente = model.IdCliente,
            UsuarioGuid = model.UsuarioGuid,
            Username = model.Username,
            Correo = model.Correo,
            PasswordHash = model.PasswordHash,
            PasswordSalt = model.PasswordSalt,
            EstadoUsuario = model.EstadoUsuario,
            EsEliminado = model.EsEliminado,
            Activo = model.Activo,
            FechaRegistroUtc = model.FechaRegistroUtc,
            CreadoPorUsuario = model.CreadoPorUsuario,
            ModificadoPorUsuario = model.ModificadoPorUsuario,
            FechaModificacionUtc = model.FechaModificacionUtc
        };
    }
}
