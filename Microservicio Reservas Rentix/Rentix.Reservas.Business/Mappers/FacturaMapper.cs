using Rentix.Reservas.Business.DTOs;
using Rentix.Reservas.DataAccess.Constants;
using Rentix.Reservas.DataManagement.Models;

namespace Rentix.Reservas.Business.Mappers;

public static class FacturaMapper
{
    public static FacturaResponse ToResponse(FacturaDataModel m) => new()
    {
        IdFactura = m.IdFactura,
        FacGuid = m.GuidFactura,
        FacIdReserva = m.IdReserva,
        FacIdCliente = m.IdCliente,
        FacNumero = m.NumeroFactura,
        FacFechaEmisionUtc = m.FechaEmision,
        FacSubtotal = m.Subtotal,
        FacImpuesto = m.ValorIva,
        FacTotal = m.Total,
        FacEstado = MapEstadoSalida(m.Estado),
        FacFechaRegistroUtc = m.FechaRegistroUtc
    };

    /// <summary>ABI se expone como ACT (monolito). INA tras anular se expone como CAN.</summary>
    public static string MapEstadoSalida(string estadoDb) => estadoDb switch
    {
        FacturaEstados.Abierta => "ACT",
        FacturaEstados.Inactiva => "CAN",
        _ => estadoDb
    };

    public static string MapEstadoEntrada(string? facEstadoCliente) =>
        string.IsNullOrWhiteSpace(facEstadoCliente) ? FacturaEstados.Abierta :
        string.Equals(facEstadoCliente, "ACT", StringComparison.OrdinalIgnoreCase) ? FacturaEstados.Abierta :
        string.Equals(facEstadoCliente, "CAN", StringComparison.OrdinalIgnoreCase) ? FacturaEstados.Inactiva :
        facEstadoCliente.Trim();
}
