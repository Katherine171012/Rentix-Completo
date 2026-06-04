using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Mappers
{
    public static class CategoriaVehiculoDataMapper
    {
        public static CategoriaVehiculoDataModel ToDataModel(CategoriaVehiculoEntity entity) => new()
        {
            IdCategoria = entity.IdCategoria,
            CategoriaGuid = entity.CategoriaGuid,
            NombreCategoria = entity.NombreCategoria,
            DescripcionCategoria = entity.DescripcionCategoria,
            EstadoCategoria = entity.EstadoCategoria,
            EsEliminado = entity.EsEliminado,
            FechaRegistroUtc = entity.FechaRegistroUtc,
            CreadoPorUsuario = entity.CreadoPorUsuario,
            FechaModificacionUtc = entity.FechaModificacionUtc,
            ModificadoPorUsuario = entity.ModificadoPorUsuario,
            RowVersion = entity.RowVersion
        };

        public static CategoriaVehiculoEntity ToEntity(CategoriaVehiculoDataModel model) => new()
        {
            IdCategoria = model.IdCategoria,
            CategoriaGuid = model.CategoriaGuid,
            NombreCategoria = model.NombreCategoria,
            DescripcionCategoria = model.DescripcionCategoria,
            EstadoCategoria = string.IsNullOrWhiteSpace(model.EstadoCategoria) ? CatalogoEstados.Activo : model.EstadoCategoria,
            EsEliminado = model.EsEliminado,
            FechaRegistroUtc = model.FechaRegistroUtc,
            CreadoPorUsuario = model.CreadoPorUsuario,
            FechaModificacionUtc = model.FechaModificacionUtc,
            ModificadoPorUsuario = model.ModificadoPorUsuario,
            RowVersion = model.RowVersion
        };
    }
}
