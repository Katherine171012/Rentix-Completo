using MicroservicioAutosBusiness.DTOs.Localizacion;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosBusiness.Mappers
{
    public static class LocalizacionBusinessMapper
    {
        public static LocalizacionResponse ToResponse(this LocalizacionDataModel model)
        {
            return new LocalizacionResponse
            {
                IdLocalizacion = model.IdLocalizacion,
                LocalizacionGuid = model.LocalizacionGuid,
                CodigoLocalizacion = model.CodigoLocalizacion,
                NombreLocalizacion = model.NombreLocalizacion,
                IdCiudad = model.IdCiudad,
                NombreCiudad = model.NombreCiudad,
                DireccionLocalizacion = model.DireccionLocalizacion,
                TelefonoContacto = model.TelefonoContacto,
                CorreoContacto = model.CorreoContacto,
                HorarioAtencion = model.HorarioAtencion,
                ZonaHoraria = model.ZonaHoraria,
                EstadoLocalizacion = model.EstadoLocalizacion,
                EsEliminado = model.EsEliminado,
                FechaRegistroUtc = model.FechaRegistroUtc
            };
        }

        public static LocalizacionDataModel ToDataModel(this CrearLocalizacionRequest request)
        {
            return new LocalizacionDataModel
            {
                NombreLocalizacion = request.NombreLocalizacion,
                IdCiudad = request.IdCiudad,
                DireccionLocalizacion = request.DireccionLocalizacion,
                TelefonoContacto = request.TelefonoContacto,
                CorreoContacto = request.CorreoContacto,
                HorarioAtencion = request.HorarioAtencion,
                ZonaHoraria = request.ZonaHoraria,
                CreadoPorUsuario = request.CreadoPorUsuario,
                OrigenRegistro = request.OrigenRegistro
            };
        }

        public static LocalizacionDataModel ToDataModel(this ActualizarLocalizacionRequest request)
        {
            return new LocalizacionDataModel
            {
                IdLocalizacion = request.IdLocalizacion,
                NombreLocalizacion = request.NombreLocalizacion,
                IdCiudad = request.IdCiudad,
                DireccionLocalizacion = request.DireccionLocalizacion,
                TelefonoContacto = request.TelefonoContacto,
                CorreoContacto = request.CorreoContacto,
                HorarioAtencion = request.HorarioAtencion,
                ZonaHoraria = request.ZonaHoraria,
                EstadoLocalizacion = request.EstadoLocalizacion
                // Nota: ModificadoPorUsuario no está en LocalizacionDataModel actualmente.
            };
        }

        public static LocalizacionFiltroDataModel ToDataModel(this LocalizacionFiltroRequest request)
        {
            return new LocalizacionFiltroDataModel
            {
                Parametro = request.Parametro,
                CodigoLocalizacion = request.CodigoLocalizacion,
                NombreLocalizacion = request.NombreLocalizacion,
                IdCiudad = request.IdCiudad,
                EstadoLocalizacion = request.EstadoLocalizacion,
                SoloActivos = request.SoloActivos,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }
    }
}
