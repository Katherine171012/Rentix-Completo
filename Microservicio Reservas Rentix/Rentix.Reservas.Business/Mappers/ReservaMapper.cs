using Rentix.Reservas.Business.DTOs;
using Rentix.Reservas.DataAccess.Constants;
using Rentix.Reservas.DataAccess.Helpers;
using Rentix.Reservas.DataManagement.Models;

namespace Rentix.Reservas.Business.Mappers;

public static class ReservaMapper
{
    public static ReservaResponse ToResponse(ReservaDataModel m, decimal resTotalExtra)
    {
        var dias = Math.Max(1, m.CantidadDiasReserva);
        var precioPorDia = dias > 0 ? Math.Round(m.SubtotalReserva / dias, 2, MidpointRounding.AwayFromZero) : 0;
        return new ReservaResponse
        {
            IdReserva = m.IdReserva,
            ResGuid = m.GuidReserva,
            ResIdCliente = m.IdCliente,
            ResIdVehiculo = m.IdVehiculo,
            ResFechaInicio = m.FechaInicio,
            ResFechaFin = m.FechaFin,
            ResPrecioPorDia = precioPorDia,
            ResSubtotal = m.SubtotalReserva,
            ResTotalExtra = resTotalExtra,
            ResTotal = m.TotalReserva,
            ResEstado = MapEstadoSalida(m.EstadoReserva),
            ResObservacion = m.ObservacionesReserva,
            ResFechaRegistroUtc = m.FechaRegistroUtc,
            ResCreadoPorUsuario = m.CreadoPorUsuario,
            ResNumeroPublico = string.IsNullOrWhiteSpace(m.CodigoReserva) ? $"R-{m.IdReserva:D8}" : m.CodigoReserva,
            ResExpiracionPendienteUtc = null,
            DiasAlquiler = m.CantidadDiasReserva,
            Cliente = null,
            Vehiculo = null,
            Extras = Array.Empty<ReservaExtraDetalleResponse>(),
            Conductores = Array.Empty<ReservaConductorDetalleResponse>()
        };
    }

    /// <summary>El monolito usa CUR para reserva en curso; en Rentix_ReservasDB el código equivalente es EMI.</summary>
    public static string MapEstadoSalida(string estadoDb) =>
        estadoDb == ReservaEstados.Emitida ? "CUR" : estadoDb;

    public static string MapEstadoEntradaAdministrativa(string estadoCliente) =>
        string.Equals(estadoCliente, "CUR", StringComparison.OrdinalIgnoreCase) ? ReservaEstados.Emitida : estadoCliente.Trim();

    public static ReservaDataModel ToDataModel(CrearReservaRequest r, int idLocRec, int idLocDev, string origenCanal, string servicioOrigen, short edad, string codigoReserva, decimal precioPorDia, int dias, decimal subtotal, decimal iva, decimal total)
    {
        var fi = DateTimeUtcHelper.EnsureUtc(r.ResFechaInicio);
        var ff = DateTimeUtcHelper.EnsureUtc(r.ResFechaFin);
        return new ReservaDataModel
        {
            CodigoReserva = codigoReserva,
            IdCliente = r.ResIdCliente,
            IdVehiculo = r.ResIdVehiculo,
            IdLocalizacionRecogida = idLocRec,
            IdLocalizacionDevolucion = idLocDev,
            FechaRecogida = DateOnly.FromDateTime(fi),
            FechaDevolucion = DateOnly.FromDateTime(ff),
            HoraRecogida = TimeOnly.FromDateTime(fi),
            HoraDevolucion = TimeOnly.FromDateTime(ff),
            FechaHoraRecogida = fi,
            FechaHoraDevolucion = ff,
            EdadConductorPrincipal = edad,
            CantidadDiasReserva = dias,
            SubtotalReserva = subtotal,
            ValorIva = iva,
            TotalReserva = total,
            ObservacionesReserva = r.ResObservacion,
            OrigenCanalReserva = origenCanal,
            EstadoReserva = ReservaEstados.Pendiente,
            ServicioOrigen = servicioOrigen,
            CreadoPorUsuario = r.ResCreadoPorUsuario,
            FechaInicio = fi,
            FechaFin = ff
        };
    }
}
