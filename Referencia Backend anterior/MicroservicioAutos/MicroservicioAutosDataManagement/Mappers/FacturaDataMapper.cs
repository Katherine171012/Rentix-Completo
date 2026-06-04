using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Mappers
{
    public static class FacturaDataMapper
    {
        public static FacturaDataModel ToDataModel(FacturaEntity entity) => new()
        {
            IdFactura = entity.IdFactura,
            FacGuid = entity.FacGuid,
            FacIdReserva = entity.FacIdReserva,
            FacIdCliente = entity.FacIdCliente,
            FacNumero = entity.FacNumero,
            FacFechaEmisionUtc = entity.FacFechaEmisionUtc,
            FacSubtotal = entity.FacSubtotal,
            FacImpuesto = entity.FacImpuesto,
            FacTotal = entity.FacTotal,
            FacEstado = entity.FacEstado,
            FacEsEliminado = entity.FacEsEliminado,
            FacFechaRegistroUtc = entity.FacFechaRegistroUtc,
            FacCreadoPorUsuario = entity.FacCreadoPorUsuario,
            FacModificadoPorUsuario = entity.FacModificadoPorUsuario,
            FacFechaModificacionUtc = entity.FacFechaModificacionUtc,
            FacModificadoDesde = entity.FacModificadoDesde,
            FacAccionUltima = entity.FacAccionUltima
        };

        public static FacturaEntity ToEntity(FacturaDataModel model) => new()
        {
            IdFactura = model.IdFactura,
            FacGuid = model.FacGuid,
            FacIdReserva = model.FacIdReserva,
            FacIdCliente = model.FacIdCliente,
            FacNumero = model.FacNumero,
            FacFechaEmisionUtc = model.FacFechaEmisionUtc,
            FacSubtotal = model.FacSubtotal,
            FacImpuesto = model.FacImpuesto,
            FacTotal = model.FacTotal,
            FacEstado = model.FacEstado,
            FacEsEliminado = model.FacEsEliminado,
            FacFechaRegistroUtc = model.FacFechaRegistroUtc,
            FacCreadoPorUsuario = model.FacCreadoPorUsuario,
            FacModificadoPorUsuario = model.FacModificadoPorUsuario,
            FacFechaModificacionUtc = model.FacFechaModificacionUtc,
            FacModificadoDesde = model.FacModificadoDesde,
            FacAccionUltima = model.FacAccionUltima
        };
    }
}
