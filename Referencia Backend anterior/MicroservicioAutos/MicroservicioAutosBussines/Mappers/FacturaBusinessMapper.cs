using MicroservicioAutosBusiness.DTOs.Factura;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosBusiness.Mappers
{
    public static class FacturaBusinessMapper
    {
        public static FacturaResponse ToResponse(this FacturaDataModel model)
        {
            return new FacturaResponse
            {
                IdFactura = model.IdFactura,
                FacGuid = model.FacGuid,
                FacIdReserva = model.FacIdReserva,
                FacIdCliente = model.FacIdCliente,
                FacNumero = model.FacNumero,
                FacFechaEmisionUtc = model.FacFechaEmisionUtc,
                FacSubtotal = model.FacSubtotal,
                FacImpuesto = model.FacImpuesto,
                FacTotal = model.FacTotal,
                FacEstado = model.FacEstado,
                FacFechaRegistroUtc = model.FacFechaRegistroUtc
            };
        }

        public static FacturaDataModel ToDataModel(this GenerarFacturaRequest request)
        {
            return new FacturaDataModel
            {
                FacIdReserva = request.FacIdReserva,
                FacIdCliente = request.FacIdCliente,
                FacNumero = request.FacNumero,
                FacSubtotal = request.FacSubtotal,
                FacImpuesto = request.FacImpuesto,
                FacTotal = request.FacTotal,
                FacEstado = string.IsNullOrWhiteSpace(request.FacEstado)
                    ? FacturaEstados.Activa
                    : request.FacEstado.Trim(),
                FacCreadoPorUsuario = request.FacCreadoPorUsuario
            };
        }

        public static FacturaFiltroDataModel ToDataModel(this FacturaFiltroRequest request)
        {
            return new FacturaFiltroDataModel
            {
                FacIdCliente = request.FacIdCliente,
                FacNumero = request.FacNumero,
                FacEstado = request.FacEstado,
                FacIdReserva = request.FacIdReserva,
                FacFechaDesde = request.FacFechaDesde,
                FacFechaHasta = request.FacFechaHasta,
                FacCreadoPorUsuario = request.FacCreadoPorUsuario,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }
    }
}
