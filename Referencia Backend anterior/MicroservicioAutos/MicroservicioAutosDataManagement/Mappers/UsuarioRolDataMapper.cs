using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Mappers
{
    public static class UsuarioRolDataMapper
    {
        public static UsuarioRolDataModel ToDataModel(UsuarioRolEntity entity) => new()
        {
            IdUsuarioRol = entity.IdUsuarioRol,
            IdUsuario = entity.IdUsuario,
            IdRol = entity.IdRol,
            NombreRol = entity.Rol?.NombreRol,
            EstadoUsuarioRol = entity.EstadoUsuarioRol,
            EsEliminado = entity.EsEliminado,
            Activo = entity.Activo,
            FechaRegistroUtc = entity.FechaRegistroUtc,
            CreadoPorUsuario = entity.CreadoPorUsuario,
            ModificadoPorUsuario = entity.ModificadoPorUsuario,
            FechaModificacionUtc = entity.FechaModificacionUtc
        };

        public static UsuarioRolEntity ToEntity(UsuarioRolDataModel model) => new()
        {
            IdUsuarioRol = model.IdUsuarioRol,
            IdUsuario = model.IdUsuario,
            IdRol = model.IdRol,
            EstadoUsuarioRol = model.EstadoUsuarioRol,
            EsEliminado = model.EsEliminado,
            Activo = model.Activo,
            FechaRegistroUtc = model.FechaRegistroUtc,
            CreadoPorUsuario = model.CreadoPorUsuario,
            ModificadoPorUsuario = model.ModificadoPorUsuario,
            FechaModificacionUtc = model.FechaModificacionUtc
        };
    }
}
