using MicroservicioAutosBusiness.DTOs.ReservaConductor;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosBusiness.Mappers
{
    public static class ReservaConductorBusinessMapper
    {
        public static ReservaConductorResponse ToResponse(this ReservaConductorDataModel model)
        {
            return new ReservaConductorResponse
            {
                IdReservaXConductor = model.IdReservaXConductor,
                RxcIdReserva = model.RxcIdReserva,
                RxcIdConductor = model.RxcIdConductor,
                NombreConductor = model.NombreConductor,
                RxcEsPrincipal = model.RxcEsPrincipal,
                RxcEstado = model.RxcEstado,
                RxcFechaRegistroUtc = model.RxcFechaRegistroUtc
            };
        }

        public static ReservaConductorDataModel ToDataModel(this AsignarReservaConductorRequest request)
        {
            return new ReservaConductorDataModel
            {
                RxcIdReserva = request.RxcIdReserva,
                RxcIdConductor = request.RxcIdConductor,
                RxcEsPrincipal = request.RxcEsPrincipal,
                RxcEstado = CatalogoEstados.Activo,
                RxcFechaRegistroUtc = DateTime.UtcNow
            };
        }
    }
}
