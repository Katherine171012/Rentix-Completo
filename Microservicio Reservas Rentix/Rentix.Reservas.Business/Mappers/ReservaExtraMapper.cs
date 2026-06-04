using Rentix.Reservas.Business.DTOs;
using Rentix.Reservas.DataAccess.Constants;
using Rentix.Reservas.DataManagement.Models;

namespace Rentix.Reservas.Business.Mappers;

public static class ReservaExtraMapper
{
    public static ReservaExtraResponse ToResponse(ReservaExtraDataModel m) => new()
    {
        IdReservaXExtra = m.IdReservaExtra,
        RxeIdReserva = m.IdReserva,
        RxeIdExtra = m.IdExtra,
        NombreExtra = null,
        RxeCantidad = m.Cantidad,
        RxePrecioPorDia = m.ValorUnitarioExtra,
        RxeTotal = m.SubtotalExtra,
        RxeEstado = m.EstadoReservaExtra == ReservaExtraEstados.Activo ? "ACT" : "INA",
        RxeFechaRegistroUtc = m.FechaRegistroUtc
    };
}
