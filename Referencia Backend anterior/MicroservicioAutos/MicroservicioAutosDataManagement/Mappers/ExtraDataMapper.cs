using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Mappers
{
    public static class ExtraDataMapper
    {
        public static ExtraDataModel ToDataModel(ExtraEntity entity) => new()
        {
            IdExtra = entity.IdExtra,
            ExtraGuid = entity.ExtraGuid,
            CodigoExtra = entity.CodigoExtra,
            NombreExtra = entity.NombreExtra,
            DescripcionExtra = entity.DescripcionExtra,
            ValorFijo = entity.ValorFijo,
            EstadoExtra = entity.EstadoExtra,
            EsEliminado = entity.EsEliminado,
            FechaRegistroUtc = entity.FechaRegistroUtc,
            CreadoPorUsuario = entity.CreadoPorUsuario,
            OrigenRegistro = entity.OrigenRegistro
        };

        public static ExtraEntity ToEntity(ExtraDataModel model) => new()
        {
            IdExtra = model.IdExtra,
            ExtraGuid = model.ExtraGuid,
            CodigoExtra = model.CodigoExtra,
            NombreExtra = model.NombreExtra,
            DescripcionExtra = model.DescripcionExtra,
            ValorFijo = model.ValorFijo,
            EstadoExtra = model.EstadoExtra,
            EsEliminado = model.EsEliminado,
            FechaRegistroUtc = model.FechaRegistroUtc,
            CreadoPorUsuario = model.CreadoPorUsuario,
            OrigenRegistro = model.OrigenRegistro
        };
    }
}
