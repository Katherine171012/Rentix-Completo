using Rentix.Reservas.DataAccess.Entities;
using Rentix.Reservas.DataManagement.Models;

namespace Rentix.Reservas.DataManagement.Mappers;

public static class FacturaDataMapper
{
    public static FacturaDataModel ToDataModel(FacturaEntity e) => new()
    {
        IdFactura = e.IdFactura,
        GuidFactura = e.GuidFactura,
        IdCliente = e.IdCliente,
        FechaEmision = e.FechaEmision,
        Subtotal = e.Subtotal,
        ValorIva = e.ValorIva,
        Total = e.Total,
        ObservacionesFactura = e.ObservacionesFactura,
        OrigenCanalFactura = e.OrigenCanalFactura,
        Estado = e.Estado,
        FechaInhabilitacionUtc = e.FechaInhabilitacionUtc,
        EsEliminado = e.EsEliminado,
        FechaRegistroUtc = e.FechaRegistroUtc,
        CreadoPorUsuario = e.CreadoPorUsuario,
        ModificadoPorUsuario = e.ModificadoPorUsuario,
        FechaModificacionUtc = e.FechaModificacionUtc,
        ModificacionIp = e.ModificacionIp,
        ServicioOrigen = e.ServicioOrigen,
        MotivoInhabilitacion = e.MotivoInhabilitacion,
        RowVersion = e.RowVersion,
        IdReserva = e.IdReserva,
        NumeroFactura = e.NumeroFactura
    };

    public static FacturaEntity ToEntity(FacturaDataModel m) => new()
    {
        IdFactura = m.IdFactura,
        GuidFactura = m.GuidFactura,
        IdCliente = m.IdCliente,
        FechaEmision = m.FechaEmision,
        Subtotal = m.Subtotal,
        ValorIva = m.ValorIva,
        Total = m.Total,
        ObservacionesFactura = m.ObservacionesFactura,
        OrigenCanalFactura = m.OrigenCanalFactura,
        Estado = m.Estado,
        FechaInhabilitacionUtc = m.FechaInhabilitacionUtc,
        EsEliminado = m.EsEliminado,
        FechaRegistroUtc = m.FechaRegistroUtc,
        CreadoPorUsuario = m.CreadoPorUsuario ?? string.Empty,
        ModificadoPorUsuario = m.ModificadoPorUsuario,
        FechaModificacionUtc = m.FechaModificacionUtc,
        ModificacionIp = m.ModificacionIp,
        ServicioOrigen = m.ServicioOrigen,
        MotivoInhabilitacion = m.MotivoInhabilitacion,
        RowVersion = m.RowVersion,
        IdReserva = m.IdReserva,
        NumeroFactura = m.NumeroFactura
    };
}
