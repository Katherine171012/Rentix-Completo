using MicroservicioAutosBusiness.DTOs.ReservaExtra;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosBusiness.Mappers
{
    public static class ReservaExtraBusinessMapper
    {
        public static ReservaExtraResponse ToResponse(this ReservaExtraDataModel model)
        {
            return new ReservaExtraResponse
            {
                IdReservaXExtra = model.IdReservaXExtra,
                RxeIdReserva = model.RxeIdReserva,
                RxeIdExtra = model.RxeIdExtra,
                NombreExtra = model.NombreExtra,
                RxeCantidad = model.RxeCantidad,
                RxePrecioPorDia = model.RxePrecioPorDia,
                RxeTotal = model.RxeTotal,
                RxeEstado = model.RxeEstado,
                RxeFechaRegistroUtc = model.RxeFechaRegistroUtc
            };
        }

        public static ReservaExtraDataModel ToDataModel(this AgregarReservaExtraRequest request)
        {
            return new ReservaExtraDataModel
            {
                RxeIdReserva = request.RxeIdReserva,
                RxeIdExtra = request.RxeIdExtra,
                RxeCantidad = request.RxeCantidad,
                RxePrecioPorDia = request.RxePrecioPorDia,
                RxeEstado = CatalogoEstados.Activo,
                RxeFechaRegistroUtc = DateTime.UtcNow
            };
        }
    }
}
