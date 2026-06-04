using Rentix.Reservas.DataAccess.Entities;
using Rentix.Reservas.DataManagement.Models;

namespace Rentix.Reservas.DataManagement.Mappers;

public static class ReservaExtraDataMapper
{
    public static ReservaExtraDataModel ToDataModel(ReservaExtraEntity e) => new()
    {
        IdReservaExtra = e.IdReservaExtra,
        ReservaExtraGuid = e.ReservaExtraGuid,
        IdReserva = e.IdReserva,
        IdExtra = e.IdExtra,
        Cantidad = e.Cantidad,
        ValorUnitarioExtra = e.ValorUnitarioExtra,
        SubtotalExtra = e.SubtotalExtra,
        EstadoReservaExtra = e.EstadoReservaExtra,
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

    public static ReservaExtraEntity ToEntity(ReservaExtraDataModel m) => new()
    {
        IdReservaExtra = m.IdReservaExtra,
        ReservaExtraGuid = m.ReservaExtraGuid,
        IdReserva = m.IdReserva,
        IdExtra = m.IdExtra,
        Cantidad = m.Cantidad,
        ValorUnitarioExtra = m.ValorUnitarioExtra,
        SubtotalExtra = m.SubtotalExtra,
        EstadoReservaExtra = m.EstadoReservaExtra,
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
