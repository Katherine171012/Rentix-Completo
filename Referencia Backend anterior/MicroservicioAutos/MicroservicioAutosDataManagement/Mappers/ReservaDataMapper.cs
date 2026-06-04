using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Mappers
{
    public static class ReservaDataMapper
    {
        public static ReservaDataModel ToDataModel(ReservaEntity entity) => new()
        {
            IdReserva = entity.IdReserva,
            ResGuid = entity.ResGuid,
            ResIdCliente = entity.ResIdCliente,
            ResIdVehiculo = entity.ResIdVehiculo,
            ResFechaInicio = entity.ResFechaInicio,
            ResFechaFin = entity.ResFechaFin,
            ResPrecioPorDia = entity.ResPrecioPorDia,
            ResSubtotal = entity.ResSubtotal,
            ResTotalExtra = entity.ResTotalExtra,
            ResTotal = entity.ResTotal,
            ResEstado = entity.ResEstado,
            ResObservacion = entity.ResObservacion,
            ResEsEliminado = entity.ResEsEliminado,
            ResFechaRegistroUtc = entity.ResFechaRegistroUtc,
            ResCreadoPorUsuario = entity.ResCreadoPorUsuario,
            ResModificadoPorUsuario = entity.ResModificadoPorUsuario,
            ResFechaModificacionUtc = entity.ResFechaModificacionUtc,
            ResModificadoDesde = entity.ResModificadoDesde,
            ResAccionUltima = entity.ResAccionUltima
        };

        public static ReservaEntity ToEntity(ReservaDataModel model) => new()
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
            ResEsEliminado = model.ResEsEliminado,
            ResFechaRegistroUtc = model.ResFechaRegistroUtc,
            ResCreadoPorUsuario = model.ResCreadoPorUsuario,
            ResModificadoPorUsuario = model.ResModificadoPorUsuario,
            ResFechaModificacionUtc = model.ResFechaModificacionUtc,
            ResModificadoDesde = model.ResModificadoDesde,
            ResAccionUltima = model.ResAccionUltima
        };
    }
}
