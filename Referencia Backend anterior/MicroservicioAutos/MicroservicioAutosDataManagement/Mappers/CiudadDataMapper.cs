using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Mappers
{
    public static class CiudadDataMapper
    {
        public static CiudadDataModel ToDataModel(CiudadEntity entity) => new()
        {
            IdCiudad = entity.IdCiudad,
            CiudadGuid = entity.CiudadGuid,
            NombreCiudad = entity.NombreCiudad,
            IdPais = entity.IdPais,
            NombrePais = entity.Pais?.NombrePais,
            EstadoCiudad = entity.EstadoCiudad,
            EsEliminado = entity.EsEliminado,
            FechaRegistroUtc = entity.FechaRegistroUtc,
            CreadoPorUsuario = entity.CreadoPorUsuario,
            FechaModificacionUtc = entity.FechaModificacionUtc,
            ModificadoPorUsuario = entity.ModificadoPorUsuario,
            RowVersion = entity.RowVersion
        };

        public static CiudadEntity ToEntity(CiudadDataModel model) => new()
        {
            IdCiudad = model.IdCiudad,
            CiudadGuid = model.CiudadGuid,
            NombreCiudad = model.NombreCiudad,
            IdPais = model.IdPais,
            EstadoCiudad = string.IsNullOrWhiteSpace(model.EstadoCiudad) ? CatalogoEstados.Activo : model.EstadoCiudad,
            EsEliminado = model.EsEliminado,
            FechaRegistroUtc = model.FechaRegistroUtc,
            CreadoPorUsuario = model.CreadoPorUsuario,
            FechaModificacionUtc = model.FechaModificacionUtc,
            ModificadoPorUsuario = model.ModificadoPorUsuario,
            RowVersion = model.RowVersion
        };
    }
}
