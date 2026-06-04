using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Mappers
{
    public static class LocalizacionDataMapper
    {
        public static LocalizacionDataModel ToDataModel(LocalizacionEntity entity) => new()
        {
            IdLocalizacion = entity.IdLocalizacion,
            LocalizacionGuid = entity.LocalizacionGuid,
            CodigoLocalizacion = entity.CodigoLocalizacion,
            NombreLocalizacion = entity.NombreLocalizacion,
            IdCiudad = entity.IdCiudad,
            NombreCiudad = entity.Ciudad?.NombreCiudad,
            DireccionLocalizacion = entity.DireccionLocalizacion,
            TelefonoContacto = entity.TelefonoContacto,
            CorreoContacto = entity.CorreoContacto,
            HorarioAtencion = entity.HorarioAtencion,
            ZonaHoraria = entity.ZonaHoraria,
            EstadoLocalizacion = entity.EstadoLocalizacion,
            EsEliminado = entity.EsEliminado,
            FechaRegistroUtc = entity.FechaRegistroUtc,
            CreadoPorUsuario = entity.CreadoPorUsuario,
            OrigenRegistro = entity.OrigenRegistro
        };

        public static LocalizacionEntity ToEntity(LocalizacionDataModel model) => new()
        {
            IdLocalizacion = model.IdLocalizacion,
            LocalizacionGuid = model.LocalizacionGuid,
            CodigoLocalizacion = model.CodigoLocalizacion,
            NombreLocalizacion = model.NombreLocalizacion,
            IdCiudad = model.IdCiudad,
            DireccionLocalizacion = model.DireccionLocalizacion,
            TelefonoContacto = model.TelefonoContacto,
            CorreoContacto = model.CorreoContacto,
            HorarioAtencion = model.HorarioAtencion,
            ZonaHoraria = model.ZonaHoraria,
            EstadoLocalizacion = model.EstadoLocalizacion,
            EsEliminado = model.EsEliminado,
            FechaRegistroUtc = model.FechaRegistroUtc,
            CreadoPorUsuario = model.CreadoPorUsuario,
            OrigenRegistro = model.OrigenRegistro
        };
    }
}
