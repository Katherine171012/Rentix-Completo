using Rentix.Reservas.DataAccess.Entities;
using Rentix.Reservas.DataManagement.Models;

namespace Rentix.Reservas.DataManagement.Mappers;

public static class ReservaConductorDataMapper
{
    public static ReservaConductorDataModel ToDataModel(ReservaConductorEntity e) => new()
    {
        IdReservaConductor = e.IdReservaConductor,
        ReservaConductorGuid = e.ReservaConductorGuid,
        IdReserva = e.IdReserva,
        IdConductor = e.IdConductor,
        TipoConductor = e.TipoConductor,
        EsPrincipal = e.EsPrincipal,
        FechaAsignacionUtc = e.FechaAsignacionUtc,
        EstadoReservaConductor = e.EstadoReservaConductor,
        EsEliminado = e.EsEliminado,
        FechaRegistroUtc = e.FechaRegistroUtc,
        CreadoPorUsuario = e.CreadoPorUsuario,
        ModificadoPorUsuario = e.ModificadoPorUsuario,
        FechaModificacionUtc = e.FechaModificacionUtc,
        ModificadoDesdeIp = e.ModificadoDesdeIp,
        FechaInhabilitacionUtc = e.FechaInhabilitacionUtc,
        MotivoInhabilitacion = e.MotivoInhabilitacion,
        RowVersion = e.RowVersion,
        OrigenRegistro = e.OrigenRegistro
    };

    public static ReservaConductorEntity ToEntity(ReservaConductorDataModel m) => new()
    {
        IdReservaConductor = m.IdReservaConductor,
        ReservaConductorGuid = m.ReservaConductorGuid,
        IdReserva = m.IdReserva,
        IdConductor = m.IdConductor,
        TipoConductor = m.TipoConductor,
        EsPrincipal = m.EsPrincipal,
        FechaAsignacionUtc = m.FechaAsignacionUtc,
        EstadoReservaConductor = m.EstadoReservaConductor,
        EsEliminado = m.EsEliminado,
        FechaRegistroUtc = m.FechaRegistroUtc,
        CreadoPorUsuario = m.CreadoPorUsuario ?? string.Empty,
        ModificadoPorUsuario = m.ModificadoPorUsuario,
        FechaModificacionUtc = m.FechaModificacionUtc,
        ModificadoDesdeIp = m.ModificadoDesdeIp,
        FechaInhabilitacionUtc = m.FechaInhabilitacionUtc,
        MotivoInhabilitacion = m.MotivoInhabilitacion,
        RowVersion = m.RowVersion,
        OrigenRegistro = m.OrigenRegistro
    };
}
