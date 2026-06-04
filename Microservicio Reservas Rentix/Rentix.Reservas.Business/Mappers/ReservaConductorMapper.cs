using Rentix.Reservas.Business.DTOs;
using Rentix.Reservas.DataAccess.Constants;
using Rentix.Reservas.DataManagement.Models;

namespace Rentix.Reservas.Business.Mappers;

public static class ReservaConductorMapper
{
    public static ReservaConductorResponse ToResponse(ReservaConductorDataModel m) => new()
    {
        IdReservaXConductor = m.IdReservaConductor,
        RxcIdReserva = m.IdReserva,
        RxcIdConductor = m.IdConductor,
        NombreConductor = null,
        RxcEsPrincipal = m.EsPrincipal,
        RxcEstado = m.EstadoReservaConductor == ReservaConductorEstados.Activo ? "ACT" : "INA",
        RxcFechaRegistroUtc = m.FechaRegistroUtc
    };
}
