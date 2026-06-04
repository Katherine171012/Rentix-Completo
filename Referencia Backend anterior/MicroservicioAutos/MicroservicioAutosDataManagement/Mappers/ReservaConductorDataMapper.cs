using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Mappers
{
    public static class ReservaConductorDataMapper
    {
        public static ReservaConductorDataModel ToDataModel(ReservaConductorEntity entity) => new()
        {
            IdReservaXConductor = entity.IdReservaXConductor,
            RxcIdReserva = entity.RxcIdReserva,
            RxcIdConductor = entity.RxcIdConductor,
            CodigoConductor = entity.Conductor?.CodigoConductor,
            NombreConductor = entity.Conductor != null
                ? $"{entity.Conductor.ConNombre1} {entity.Conductor.ConNombre2} {entity.Conductor.ConApellido1} {entity.Conductor.ConApellido2}".Replace("  ", " ").Trim()
                : null,
            NumeroLicencia = entity.Conductor?.NumeroLicencia,
            FechaVencimientoLicencia = entity.Conductor?.FechaVencimientoLicencia,
            EstadoConductor = entity.Conductor?.EstadoConductor,
            ConductorEsEliminado = entity.Conductor?.EsEliminado ?? false,
            RxcEsPrincipal = entity.RxcEsPrincipal,
            RxcEstado = entity.RxcEstado,
            RxcFechaRegistroUtc = entity.RxcFechaRegistroUtc
        };

        public static ReservaConductorEntity ToEntity(ReservaConductorDataModel model) => new()
        {
            IdReservaXConductor = model.IdReservaXConductor,
            RxcIdReserva = model.RxcIdReserva,
            RxcIdConductor = model.RxcIdConductor,
            RxcEsPrincipal = model.RxcEsPrincipal,
            RxcEstado = model.RxcEstado,
            RxcFechaRegistroUtc = model.RxcFechaRegistroUtc
        };
    }
}
