using Rentix.Reservas.DataAccess.Entities;
using Rentix.Reservas.DataManagement.Models;

namespace Rentix.Reservas.DataManagement.Mappers;

public static class ReservaDataMapper
{
    public static ReservaDataModel ToDataModel(ReservaEntity e) => new()
    {
        IdReserva = e.IdReserva,
        GuidReserva = e.GuidReserva,
        CodigoReserva = e.CodigoReserva,
        IdCliente = e.IdCliente,
        IdVehiculo = e.IdVehiculo,
        IdLocalizacionRecogida = e.IdLocalizacionRecogida,
        IdLocalizacionDevolucion = e.IdLocalizacionDevolucion,
        FechaReservaUtc = e.FechaReservaUtc,
        FechaRecogida = e.FechaRecogida,
        HoraRecogida = e.HoraRecogida,
        FechaDevolucion = e.FechaDevolucion,
        HoraDevolucion = e.HoraDevolucion,
        FechaHoraRecogida = e.FechaHoraRecogida,
        FechaHoraDevolucion = e.FechaHoraDevolucion,
        EdadConductorPrincipal = e.EdadConductorPrincipal,
        CantidadDiasReserva = e.CantidadDiasReserva,
        SubtotalReserva = e.SubtotalReserva,
        ValorIva = e.ValorIva,
        TotalReserva = e.TotalReserva,
        ObservacionesReserva = e.ObservacionesReserva,
        OrigenCanalReserva = e.OrigenCanalReserva,
        EstadoReserva = e.EstadoReserva,
        FechaConfirmacionUtc = e.FechaConfirmacionUtc,
        FechaCancelacionUtc = e.FechaCancelacionUtc,
        MotivoCancelacion = e.MotivoCancelacion,
        EsEliminado = e.EsEliminado,
        FechaInhabilitacionUtc = e.FechaInhabilitacionUtc,
        MotivoInhabilitacion = e.MotivoInhabilitacion,
        FechaRegistroUtc = e.FechaRegistroUtc,
        CreadoPorUsuario = e.CreadoPorUsuario,
        ModificadoPorUsuario = e.ModificadoPorUsuario,
        FechaModificacionUtc = e.FechaModificacionUtc,
        ModificacionIp = e.ModificacionIp,
        ServicioOrigen = e.ServicioOrigen,
        RowVersion = e.RowVersion,
        FechaInicio = e.FechaInicio,
        FechaFin = e.FechaFin
    };

    public static ReservaEntity ToEntity(ReservaDataModel m) => new()
    {
        IdReserva = m.IdReserva,
        GuidReserva = m.GuidReserva,
        CodigoReserva = m.CodigoReserva,
        IdCliente = m.IdCliente,
        IdVehiculo = m.IdVehiculo,
        IdLocalizacionRecogida = m.IdLocalizacionRecogida,
        IdLocalizacionDevolucion = m.IdLocalizacionDevolucion,
        FechaReservaUtc = m.FechaReservaUtc,
        FechaRecogida = m.FechaRecogida,
        HoraRecogida = m.HoraRecogida,
        FechaDevolucion = m.FechaDevolucion,
        HoraDevolucion = m.HoraDevolucion,
        FechaHoraRecogida = m.FechaHoraRecogida,
        FechaHoraDevolucion = m.FechaHoraDevolucion,
        EdadConductorPrincipal = m.EdadConductorPrincipal,
        CantidadDiasReserva = m.CantidadDiasReserva,
        SubtotalReserva = m.SubtotalReserva,
        ValorIva = m.ValorIva,
        TotalReserva = m.TotalReserva,
        ObservacionesReserva = m.ObservacionesReserva,
        OrigenCanalReserva = m.OrigenCanalReserva,
        EstadoReserva = m.EstadoReserva,
        FechaConfirmacionUtc = m.FechaConfirmacionUtc,
        FechaCancelacionUtc = m.FechaCancelacionUtc,
        MotivoCancelacion = m.MotivoCancelacion,
        EsEliminado = m.EsEliminado,
        FechaInhabilitacionUtc = m.FechaInhabilitacionUtc,
        MotivoInhabilitacion = m.MotivoInhabilitacion,
        FechaRegistroUtc = m.FechaRegistroUtc,
        CreadoPorUsuario = m.CreadoPorUsuario ?? string.Empty,
        ModificadoPorUsuario = m.ModificadoPorUsuario,
        FechaModificacionUtc = m.FechaModificacionUtc,
        ModificacionIp = m.ModificacionIp,
        ServicioOrigen = m.ServicioOrigen,
        RowVersion = m.RowVersion,
        FechaInicio = m.FechaInicio,
        FechaFin = m.FechaFin
    };
}
