using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Mappers
{
    public static class ReservaExtraDataMapper
    {
        public static ReservaExtraDataModel ToDataModel(ReservaExtraEntity entity) => new()
        {
            IdReservaXExtra = entity.IdReservaXExtra,
            RxeIdReserva = entity.RxeIdReserva,
            RxeIdExtra = entity.RxeIdExtra,
            NombreExtra = entity.Extra?.NombreExtra,
            RxeCantidad = entity.RxeCantidad,
            RxePrecioPorDia = entity.RxePrecioPorDia,
            RxeTotal = entity.RxeTotal,
            RxeEstado = entity.RxeEstado,
            RxeFechaRegistroUtc = entity.RxeFechaRegistroUtc
        };

        public static ReservaExtraEntity ToEntity(ReservaExtraDataModel model) => new()
        {
            IdReservaXExtra = model.IdReservaXExtra,
            RxeIdReserva = model.RxeIdReserva,
            RxeIdExtra = model.RxeIdExtra,
            RxeCantidad = model.RxeCantidad,
            RxePrecioPorDia = model.RxePrecioPorDia,
            RxeTotal = model.RxeTotal,
            RxeEstado = model.RxeEstado,
            RxeFechaRegistroUtc = model.RxeFechaRegistroUtc
        };
    }
}
