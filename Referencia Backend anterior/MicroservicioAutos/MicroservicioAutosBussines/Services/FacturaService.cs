using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Factura;
using MicroservicioAutosBusiness.Exceptions;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosBusiness.Mappers;
using MicroservicioAutosBusiness.Validators;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Interfaces;
using Microsoft.Extensions.Options;
using MicroservicioAutosBusiness.Models.Settings;

namespace MicroservicioAutosBusiness.Services
{
    public class FacturaService : IFacturaService
    {
        private readonly IFacturaDataService _facturaDataService;
        private readonly IReservaDataService _reservaDataService;
        private readonly IClienteDataService _clienteDataService;
        private readonly CommerceReservaSettings _commerce;

        public FacturaService(
            IFacturaDataService facturaDataService, 
            IReservaDataService reservaDataService, 
            IClienteDataService clienteDataService,
            IOptions<CommerceReservaSettings> commerceOptions)
        {
            _facturaDataService = facturaDataService;
            _reservaDataService = reservaDataService;
            _clienteDataService = clienteDataService;
            _commerce = commerceOptions.Value ?? new CommerceReservaSettings();
        }

        public async Task<FacturaResponse> GenerarFacturaAsync(GenerarFacturaRequest request, CancellationToken cancellationToken = default)
        {
            var errors = FacturaValidator.ValidarGeneracion(request);
            if (errors.Count > 0) throw new ValidationException("Error al generar factura", errors);

            var reserva = await _reservaDataService.ObtenerPorIdAsync(request.FacIdReserva, cancellationToken);
            if (reserva == null) throw new NotFoundException("Reserva no encontrada.");

            var cliente = await _clienteDataService.ObtenerPorIdAsync(request.FacIdCliente, cancellationToken);
            if (cliente == null) throw new NotFoundException("Cliente no encontrado.");

            var existe = await _facturaDataService.ListarPorReservaAsync(request.FacIdReserva, cancellationToken);
            if (existe.Any())
                throw new ConflictException("Solo se permite una factura por reserva.");

            if (string.IsNullOrWhiteSpace(request.FacNumero))
                request.FacNumero = await GenerarNumeroFacSecuencialAsync(cancellationToken);

            var subtotalBase = request.FacSubtotal > 0
                ? request.FacSubtotal
                : reserva.ResSubtotal + reserva.ResTotalExtra;
            var impuestoPorcentaje = _commerce.ImpuestoPorcentaje > 0 ? _commerce.ImpuestoPorcentaje : 15m;
            var impuestoCalculado = Math.Round(subtotalBase * (impuestoPorcentaje / 100m), 2, MidpointRounding.AwayFromZero);
            var totalCalculado = subtotalBase + impuestoCalculado;

            request.FacSubtotal = subtotalBase;
            request.FacImpuesto = impuestoCalculado;
            request.FacTotal = totalCalculado;

            var result = await _facturaDataService.CrearAsync(request.ToDataModel(), cancellationToken);
            return result.ToResponse();
        }

        public async Task<FacturaResponse?> ObtenerPorIdAsync(int idFactura, string? usuario, bool esAdministrador, CancellationToken cancellationToken = default)
        {
            var result = await _facturaDataService.ObtenerPorIdAsync(idFactura, cancellationToken);
            if (result == null) throw new NotFoundException($"Factura con ID {idFactura} no encontrada.");
            if (!esAdministrador && !EsFacturaDelUsuario(result, usuario))
                throw new NotFoundException($"Factura con ID {idFactura} no encontrada.");
            return result.ToResponse();
        }

        public async Task<IEnumerable<FacturaResponse>> ListarFacturasAsync(string? usuario, bool esAdministrador, CancellationToken cancellationToken = default)
        {
            var results = await _facturaDataService.ListarAsync(cancellationToken);
            if (!esAdministrador)
                results = results.Where(f => EsFacturaDelUsuario(f, usuario)).ToList();
            return results.Select(x => x.ToResponse());
        }

        public async Task<BusinessPagedResult<FacturaResponse>> BuscarFacturasAsync(FacturaFiltroRequest filtro, CancellationToken cancellationToken = default)
        {
            var pagedResult = await _facturaDataService.BuscarPaginadoAsync(filtro.ToDataModel(), cancellationToken);
            
            return new BusinessPagedResult<FacturaResponse>
            {
                Items = pagedResult.Items.Select(x => x.ToResponse()).ToList(),
                PageNumber = pagedResult.PageNumber,
                PageSize = pagedResult.PageSize,
                TotalRecords = pagedResult.TotalRecords
            };
        }

        public async Task<FacturaResponse?> ObtenerPorReservaAsync(int idReserva, string? usuario, bool esAdministrador, CancellationToken cancellationToken = default)
        {
            var facturas = await _facturaDataService.ListarPorReservaAsync(idReserva, cancellationToken);
            var factura = facturas.OrderByDescending(f => f.FacFechaEmisionUtc).FirstOrDefault();
            if (factura != null && !esAdministrador && !EsFacturaDelUsuario(factura, usuario))
                return null;
            return factura?.ToResponse();
        }

        public async Task<IEnumerable<FacturaResponse>> ListarPorClienteAsync(int idCliente, string? usuario, bool esAdministrador, CancellationToken cancellationToken = default)
        {
            var facturas = await _facturaDataService.ListarPorClienteAsync(idCliente, cancellationToken);
            if (!esAdministrador)
                facturas = facturas.Where(f => EsFacturaDelUsuario(f, usuario)).ToList();
            return facturas.Select(x => x.ToResponse());
        }

        public async Task<string> GenerarTextoImpresionAsync(int idFactura, string? usuario, bool esAdministrador, CancellationToken cancellationToken = default)
        {
            var fac = await _facturaDataService.ObtenerPorIdAsync(idFactura, cancellationToken)
                ?? throw new NotFoundException($"Factura con ID {idFactura} no encontrada.");
            if (!esAdministrador && !EsFacturaDelUsuario(fac, usuario))
                throw new NotFoundException($"Factura con ID {idFactura} no encontrada.");

            var sb = new StringBuilder();
            sb.AppendLine($"Factura: {fac.FacNumero}");
            sb.AppendLine($"IdFactura: {fac.IdFactura}");
            sb.AppendLine($"IdReserva: {fac.FacIdReserva}");
            sb.AppendLine($"IdCliente: {fac.FacIdCliente}");
            sb.AppendLine($"FechaEmisionUTC: {fac.FacFechaEmisionUtc:O}");
            sb.AppendLine($"Estado: {fac.FacEstado}");
            sb.AppendLine($"Subtotal: {fac.FacSubtotal:0.00}");
            sb.AppendLine($"IVA: {fac.FacImpuesto:0.00}");
            sb.AppendLine($"Total: {fac.FacTotal:0.00}");
            return sb.ToString();
        }

        public async Task<OperationResult> AnularFacturaAsync(int idFactura, string usuario, CancellationToken cancellationToken = default)
        {
            var factura = await _facturaDataService.ObtenerPorIdAsync(idFactura, cancellationToken);
            if (factura == null) return OperationResult.Fail("Factura no encontrada.");

            if (factura.FacEstado == FacturaEstados.Cancelada ||
                string.Equals(factura.FacEstado, FacturaEstados.AnuladaLegacy, StringComparison.OrdinalIgnoreCase))
                return OperationResult.Fail("No se puede cancelar una factura ya cancelada.");

            if (factura.FacEstado == FacturaEstados.Inactiva)
                return OperationResult.Fail("No se puede cancelar una factura inactiva.");

            await _facturaDataService.CambiarEstadoAsync(idFactura, FacturaEstados.Cancelada, usuario, cancellationToken);
            return OperationResult.Ok("Factura cancelada exitosamente.");
        }

        private static bool EsFacturaDelUsuario(MicroservicioAutosDataManagement.Models.FacturaDataModel factura, string? usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario)) return false;
            return !string.IsNullOrWhiteSpace(factura.FacCreadoPorUsuario) &&
                   factura.FacCreadoPorUsuario.Equals(usuario.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        private async Task<string> GenerarNumeroFacSecuencialAsync(CancellationToken cancellationToken)
        {
            var todas = await _facturaDataService.ListarAsync(cancellationToken);
            var max = 0;
            foreach (var f in todas)
            {
                var n = f.FacNumero?.Trim() ?? string.Empty;
                if (!n.StartsWith("FAC-", StringComparison.OrdinalIgnoreCase)) continue;
                var part = n.Substring(4);
                if (int.TryParse(part, out var v) && v > max) max = v;
            }

            for (var i = max + 1; i < max + 1000; i++)
            {
                var cand = $"FAC-{i:D8}";
                var existente = await _facturaDataService.ObtenerPorNumeroAsync(cand, cancellationToken);
                if (existente == null) return cand;
            }

            throw new InvalidOperationException("No se pudo generar número secuencial FAC.");
        }
    }
}
