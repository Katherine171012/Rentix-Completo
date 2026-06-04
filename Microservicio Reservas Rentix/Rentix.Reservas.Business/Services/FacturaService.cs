using System.Text;
using Microsoft.Extensions.Options;
using Rentix.Reservas.Business.Common;
using Rentix.Reservas.Business.DTOs;
using Rentix.Reservas.Business.Exceptions;
using Rentix.Reservas.Business.Interfaces;
using Rentix.Reservas.Business.Mappers;
using Rentix.Reservas.Business.Models.Settings;
using Rentix.Reservas.DataAccess.Constants;
using Rentix.Reservas.DataManagement.Interfaces;
using Rentix.Reservas.DataManagement.Models;

namespace Rentix.Reservas.Business.Services;

public class FacturaService : IFacturaService
{
    private readonly IFacturaDataService _facturas;
    private readonly IReservaDataService _reservas;
    private readonly ReservasLegacyOptions _opt;

    public FacturaService(IFacturaDataService facturas, IReservaDataService reservas, IOptions<ReservasLegacyOptions> options)
    {
        _facturas = facturas;
        _reservas = reservas;
        _opt = options.Value;
    }

    private static string? MapEstadoFiltroEntrada(string? facEstado)
    {
        if (string.IsNullOrWhiteSpace(facEstado)) return null;
        var e = facEstado.Trim();
        if (string.Equals(e, "ACT", StringComparison.OrdinalIgnoreCase)) return FacturaEstados.Abierta;
        if (string.Equals(e, "CAN", StringComparison.OrdinalIgnoreCase)) return FacturaEstados.Inactiva;
        return e;
    }

    public async Task<FacturaResponse> GenerarFacturaAsync(GenerarFacturaRequest request, CancellationToken cancellationToken = default)
    {
        if (!await _reservas.ExistePorIdAsync(request.FacIdReserva, cancellationToken))
            throw new NotFoundException("Reserva no encontrada.");
        if (await _facturas.ExisteNumeroFacturaAsync(request.FacNumero, null, cancellationToken))
            throw new ConflictException("Ya existe una factura con ese número.");

        var model = new FacturaDataModel
        {
            IdCliente = request.FacIdCliente,
            IdReserva = request.FacIdReserva,
            NumeroFactura = request.FacNumero.Trim(),
            Subtotal = request.FacSubtotal,
            ValorIva = request.FacImpuesto,
            Total = request.FacTotal,
            Estado = FacturaMapper.MapEstadoEntrada(request.FacEstado),
            ServicioOrigen = _opt.ServicioOrigenDefault,
            CreadoPorUsuario = request.FacCreadoPorUsuario
        };
        var creada = await _facturas.CrearAsync(model, cancellationToken);
        return FacturaMapper.ToResponse(creada);
    }

    public async Task<FacturaResponse?> ObtenerPorIdAsync(int idFactura, string? usuario, bool esAdministrador, CancellationToken cancellationToken = default)
    {
        var f = await _facturas.ObtenerPorIdAsync(idFactura, cancellationToken);
        if (f is null) return null;
        if (!esAdministrador && !string.IsNullOrWhiteSpace(usuario) &&
            !string.Equals(f.CreadoPorUsuario, usuario, StringComparison.OrdinalIgnoreCase))
            return null;
        return FacturaMapper.ToResponse(f);
    }

    public async Task<IEnumerable<FacturaResponse>> ListarFacturasAsync(string? usuario, bool esAdministrador, CancellationToken cancellationToken = default)
    {
        var p = await _facturas.BuscarPaginadoAsync(null, null, null, null, null, null,
            esAdministrador ? null : usuario, 1, 5000, cancellationToken);
        return p.Items.Select(FacturaMapper.ToResponse).ToList();
    }

    public async Task<BusinessPagedResult<FacturaResponse>> BuscarFacturasAsync(FacturaFiltroRequest filtro, CancellationToken cancellationToken = default)
    {
        var p = await _facturas.BuscarPaginadoAsync(
            filtro.FacIdCliente,
            filtro.FacNumero,
            MapEstadoFiltroEntrada(filtro.FacEstado),
            filtro.FacIdReserva,
            filtro.FacFechaDesde,
            filtro.FacFechaHasta,
            filtro.FacCreadoPorUsuario,
            filtro.PageNumber,
            filtro.PageSize,
            cancellationToken);
        return new BusinessPagedResult<FacturaResponse>
        {
            Items = p.Items.Select(FacturaMapper.ToResponse).ToList(),
            PageNumber = p.PageNumber,
            PageSize = p.PageSize,
            TotalRecords = p.TotalRecords
        };
    }

    public async Task<FacturaResponse?> ObtenerPorReservaAsync(int idReserva, string? usuario, bool esAdministrador, CancellationToken cancellationToken = default)
    {
        var f = await _facturas.ObtenerPrimeraPorReservaAsync(idReserva, cancellationToken);
        if (f is null) return null;
        if (!esAdministrador && !string.IsNullOrWhiteSpace(usuario) &&
            !string.Equals(f.CreadoPorUsuario, usuario, StringComparison.OrdinalIgnoreCase))
            return null;
        return FacturaMapper.ToResponse(f);
    }

    public async Task<IEnumerable<FacturaResponse>> ListarPorClienteAsync(int idCliente, string? usuario, bool esAdministrador, CancellationToken cancellationToken = default)
    {
        var list = await _facturas.ListarPorClienteAsync(idCliente, cancellationToken);
        IEnumerable<FacturaDataModel> q = list;
        if (!esAdministrador && !string.IsNullOrWhiteSpace(usuario))
            q = list.Where(f => string.Equals(f.CreadoPorUsuario, usuario, StringComparison.OrdinalIgnoreCase));
        return q.Select(FacturaMapper.ToResponse).ToList();
    }

    public async Task<string> GenerarTextoImpresionAsync(int idFactura, string? usuario, bool esAdministrador, CancellationToken cancellationToken = default)
    {
        var f = await _facturas.ObtenerPorIdAsync(idFactura, cancellationToken)
            ?? throw new NotFoundException($"Factura con ID {idFactura} no encontrada.");
        if (!esAdministrador && !string.IsNullOrWhiteSpace(usuario) &&
            !string.Equals(f.CreadoPorUsuario, usuario, StringComparison.OrdinalIgnoreCase))
            throw new NotFoundException($"Factura con ID {idFactura} no encontrada.");

        var sb = new StringBuilder();
        sb.AppendLine($"Factura: {f.NumeroFactura}");
        sb.AppendLine($"IdFactura: {f.IdFactura}");
        sb.AppendLine($"IdReserva: {f.IdReserva}");
        sb.AppendLine($"IdCliente: {f.IdCliente}");
        sb.AppendLine($"FechaEmisionUTC: {f.FechaEmision:O}");
        sb.AppendLine($"Estado: {FacturaMapper.MapEstadoSalida(f.Estado)}");
        sb.AppendLine($"Subtotal: {f.Subtotal:0.00}");
        sb.AppendLine($"IVA: {f.ValorIva:0.00}");
        sb.AppendLine($"Total: {f.Total:0.00}");
        return sb.ToString();
    }

    public async Task<OperationResult> AnularFacturaAsync(int idFactura, string usuario, CancellationToken cancellationToken = default)
    {
        var f = await _facturas.ObtenerPorIdAsync(idFactura, cancellationToken);
        if (f is null) return OperationResult.Fail("Factura no encontrada.");
        var est = FacturaMapper.MapEstadoSalida(f.Estado);
        if (string.Equals(est, "CAN", StringComparison.OrdinalIgnoreCase))
            return OperationResult.Fail("No se puede cancelar una factura ya cancelada.");
        await _facturas.AnularAsync(idFactura, usuario, cancellationToken);
        return OperationResult.Ok("Factura cancelada exitosamente.");
    }
}
