using Rentix.Localizaciones.Business.DTOs.Localizacion;
using Rentix.Localizaciones.DataManagement.Models;

namespace Rentix.Localizaciones.Business.Mappers;

public static class LocalizacionBusinessMapper
{
    public static LocalizacionResponse ToResponse(this LocalizacionDataModel model) => new()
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
        ZonaHoraria = model.ZonaHoraria ?? string.Empty,
        EstadoLocalizacion = model.EstadoLocalizacion,
        EsEliminado = model.EsEliminado,
        FechaRegistroUtc = model.FechaRegistroUtc
    };

    public static LocalizacionDataModel ToDataModel(this CrearLocalizacionRequest request) => new()
    {
        NombreLocalizacion = request.NombreLocalizacion,
        IdCiudad = request.IdCiudad,
        DireccionLocalizacion = request.DireccionLocalizacion,
        TelefonoContacto = request.TelefonoContacto,
        CorreoContacto = request.CorreoContacto,
        HorarioAtencion = request.HorarioAtencion,
        ZonaHoraria = request.ZonaHoraria,
        CreadoPorUsuario = request.CreadoPorUsuario,
        OrigenRegistro = string.IsNullOrWhiteSpace(request.OrigenRegistro) ? "API" : request.OrigenRegistro.Trim()
    };

    public static LocalizacionDataModel ToDataModel(this ActualizarLocalizacionRequest request) => new()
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
    };

    public static LocalizacionFiltroDataModel ToDataModel(this LocalizacionFiltroRequest request) => new()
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
