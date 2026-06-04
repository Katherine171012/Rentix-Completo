using MicroservicioAutosBusiness.DTOs.Reserva;
using MicroservicioAutosBusiness.Helpers;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosBusiness.Mappers
{
    public static class ReservaBusinessMapper
    {
        public static ReservaResponse ToResponse(this ReservaDataModel model)
        {
            return new ReservaResponse
            {
                IdReserva = model.IdReserva,
                ResGuid = model.ResGuid,
                ResIdCliente = model.ResIdCliente,
                ResIdVehiculo = model.ResIdVehiculo,
                ResFechaInicio = model.ResFechaInicio,
                ResFechaFin = model.ResFechaFin,
                ResPrecioPorDia = model.ResPrecioPorDia,
                ResSubtotal = model.ResSubtotal,
                ResTotalExtra = model.ResTotalExtra,
                ResTotal = model.ResTotal,
                ResEstado = model.ResEstado,
                ResObservacion = model.ResObservacion,
                ResFechaRegistroUtc = model.ResFechaRegistroUtc,
                ResCreadoPorUsuario = model.ResCreadoPorUsuario,
                ResNumeroPublico = $"R-{model.IdReserva:D8}",
                DiasAlquiler = ReservaPrecioHelper.CalcularDiasAlquilerInclusiveUtc(
                    model.ResFechaInicio,
                    model.ResFechaFin,
                    null)
            };
        }

        public static ReservaDataModel ToDataModel(this CrearReservaRequest request)
        {
            return new ReservaDataModel
            {
                ResIdCliente = request.ResIdCliente,
                ResIdVehiculo = request.ResIdVehiculo,
                ResFechaInicio = request.ResFechaInicio,
                ResFechaFin = request.ResFechaFin,
                ResObservacion = request.ResObservacion,
                ResCreadoPorUsuario = request.ResCreadoPorUsuario
            };
        }

        public static ReservaDataModel ToDataModel(this ActualizarReservaRequest request)
        {
            return new ReservaDataModel
            {
                IdReserva = request.IdReserva,
                ResFechaInicio = request.ResFechaInicio,
                ResFechaFin = request.ResFechaFin,
                ResPrecioPorDia = request.ResPrecioPorDia,
                ResEstado = request.ResEstado,
                ResObservacion = request.ResObservacion,
                ResModificadoPorUsuario = request.ResModificadoPorUsuario,
                ResModificadoDesde = request.ResModificadoDesde
            };
        }

        public static ReservaFiltroDataModel ToDataModel(this ReservaFiltroRequest request)
        {
            return new ReservaFiltroDataModel
            {
                IdCliente = request.ResIdCliente,
                IdVehiculo = request.ResIdVehiculo,
                Estado = request.ResEstado,
                FechaDesde = request.FechaDesde,
                FechaHasta = request.FechaHasta,
                ResCreadoPorUsuario = request.ResCreadoPorUsuario,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }
    }
}
