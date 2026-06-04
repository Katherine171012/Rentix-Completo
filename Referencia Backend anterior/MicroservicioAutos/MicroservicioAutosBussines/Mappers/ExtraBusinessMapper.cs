using MicroservicioAutosBusiness.DTOs.Extra;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosBusiness.Mappers
{
    public static class ExtraBusinessMapper
    {
        public static ExtraResponse ToResponse(this ExtraDataModel model)
        {
            return new ExtraResponse
            {
                IdExtra = model.IdExtra,
                ExtraGuid = model.ExtraGuid,
                CodigoExtra = model.CodigoExtra,
                NombreExtra = model.NombreExtra,
                DescripcionExtra = model.DescripcionExtra,
                ValorFijo = model.ValorFijo,
                EstadoExtra = model.EstadoExtra,
                EsEliminado = model.EsEliminado,
                FechaRegistroUtc = model.FechaRegistroUtc
            };
        }

        public static ExtraDataModel ToDataModel(this CrearExtraRequest request)
        {
            return new ExtraDataModel
            {
                CodigoExtra = request.CodigoExtra,
                NombreExtra = request.NombreExtra,
                DescripcionExtra = request.DescripcionExtra,
                ValorFijo = request.ValorFijo,
                CreadoPorUsuario = request.CreadoPorUsuario,
                OrigenRegistro = request.OrigenRegistro
            };
        }

        public static ExtraDataModel ToDataModel(this ActualizarExtraRequest request)
        {
            return new ExtraDataModel
            {
                IdExtra = request.IdExtra,
                NombreExtra = request.NombreExtra,
                DescripcionExtra = request.DescripcionExtra,
                ValorFijo = request.ValorFijo,
                EstadoExtra = request.EstadoExtra
            };
        }
    }
}
