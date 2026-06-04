using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Mappers
{
    public static class MarcaVehiculoDataMapper
    {
        public static MarcaVehiculoDataModel ToDataModel(MarcaVehiculoEntity entity) => new()
        {
            IdMarca = entity.IdMarca,
            MarcaGuid = entity.MarcaGuid,
            NombreMarca = entity.NombreMarca,
            EstadoMarca = entity.EstadoMarca,
            EsEliminado = entity.EsEliminado,
            FechaRegistroUtc = entity.FechaRegistroUtc,
            CreadoPorUsuario = entity.CreadoPorUsuario,
            FechaModificacionUtc = entity.FechaModificacionUtc,
            ModificadoPorUsuario = entity.ModificadoPorUsuario,
            RowVersion = entity.RowVersion
        };

        public static MarcaVehiculoEntity ToEntity(MarcaVehiculoDataModel model) => new()
        {
            IdMarca = model.IdMarca,
            MarcaGuid = model.MarcaGuid,
            NombreMarca = model.NombreMarca,
            EstadoMarca = string.IsNullOrWhiteSpace(model.EstadoMarca) ? CatalogoEstados.Activo : model.EstadoMarca,
            EsEliminado = model.EsEliminado,
            FechaRegistroUtc = model.FechaRegistroUtc,
            CreadoPorUsuario = model.CreadoPorUsuario,
            FechaModificacionUtc = model.FechaModificacionUtc,
            ModificadoPorUsuario = model.ModificadoPorUsuario,
            RowVersion = model.RowVersion
        };
    }
}
