using Microsoft.Extensions.Logging;
using Rentix.Clientes.Business.Common;
using Rentix.Clientes.Business.DTOs.Booking;
using Rentix.Clientes.Business.DTOs.Cliente;
using Rentix.Clientes.Business.Exceptions;
using Rentix.Clientes.Business.Helpers;
using Rentix.Clientes.Business.Interfaces;
using Rentix.Clientes.Business.Mappers;
using Rentix.Clientes.Business.Validators;
using Rentix.Clientes.DataAccess.Constants;
using Rentix.Clientes.DataManagement.Interfaces;

namespace Rentix.Clientes.Business.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteDataService _data;
    private readonly ILogger<ClienteService> _logger;

    public ClienteService(IClienteDataService data, ILogger<ClienteService> logger)
    {
        _data = data;
        _logger = logger;
    }

    public async Task<ClienteResponse> CrearClienteAsync(CrearClienteRequest request, string? creadoPorUsuario = null, CancellationToken cancellationToken = default)
    {
        var errors = ClienteValidator.ValidarCreacion(request);
        if (errors.Count > 0)
            throw new ValidationException("Error al crear cliente", errors);

        _logger.LogInformation("CrearClienteAsync: antes de validar identificación duplicada");
        var existeIdentificacion = await DatabaseOperationHelper.ExecuteValidationQueryAsync(
            _logger,
            "validar identificación duplicada",
            ct => _data.ExisteNumeroIdentificacionCualquierEstadoAsync(request.NumeroIdentificacion, null, ct),
            cancellationToken);
        _logger.LogInformation(
            "CrearClienteAsync: después de validar identificación duplicada (existe={Existe})",
            existeIdentificacion);
        if (existeIdentificacion)
            throw new ConflictException("Ya existe un cliente con ese número de identificación.");

        _logger.LogInformation("CrearClienteAsync: antes de validar correo duplicado");
        var existeCorreo = await DatabaseOperationHelper.ExecuteValidationQueryAsync(
            _logger,
            "validar correo duplicado",
            ct => _data.ExisteCorreoCualquierEstadoAsync(request.Correo, null, ct),
            cancellationToken);
        _logger.LogInformation(
            "CrearClienteAsync: después de validar correo duplicado (existe={Existe})",
            existeCorreo);
        if (existeCorreo)
            throw new ConflictException("Ya existe un cliente con ese correo.");

        _logger.LogInformation("CrearClienteAsync: antes de crear entidad cliente (mapeo)");
        var model = ClienteBusinessMapper.ToDataModel(request);
        model.CreadoPorUsuario = string.IsNullOrWhiteSpace(creadoPorUsuario) ? null : creadoPorUsuario.Trim();
        _logger.LogInformation("CrearClienteAsync: después de crear entidad cliente, antes de persistir (AddAsync + SaveChanges)");

        var result = await DatabaseOperationHelper.ExecutePersistAsync(
            _logger,
            "persistir cliente",
            ct => _data.CrearAsync(model, ct),
            cancellationToken);
        _logger.LogInformation("CrearClienteAsync: cliente persistido IdCliente={IdCliente}", result.IdCliente);

        return ClienteBusinessMapper.ToResponse(result);
    }

    public async Task<ClienteResponse?> ObtenerPorIdAsync(int idCliente, CancellationToken cancellationToken = default)
    {
        var r = await _data.ObtenerPorIdAsync(idCliente, cancellationToken);
        return r is null ? null : ClienteBusinessMapper.ToResponse(r);
    }

    public async Task<ClienteResponse?> ObtenerPorIdentificacionAsync(string numeroIdentificacion, CancellationToken cancellationToken = default)
    {
        var r = await _data.ObtenerPorIdentificacionAsync(numeroIdentificacion, cancellationToken);
        return r is null ? null : ClienteBusinessMapper.ToResponse(r);
    }

    public async Task<ClienteResponse?> ObtenerPorUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(username))
            return null;

        var r = await _data.ObtenerPorCorreoNormalizadoAsync(username.Trim(), cancellationToken);
        return r is null ? null : ClienteBusinessMapper.ToResponse(r);
    }

    public async Task<IEnumerable<ClienteResponse>> ListarClientesAsync(bool soloActivos = false, bool inactivosAlFinal = true, CancellationToken cancellationToken = default)
    {
        var list = await _data.ListarAsync(soloActivos, inactivosAlFinal, cancellationToken);
        return list.Select(m => ClienteBusinessMapper.ToResponse(m));
    }

    public async Task<BusinessPagedResult<ClienteResponse>> BuscarClientesPaginadoAsync(ClienteFiltroRequest filtro, CancellationToken cancellationToken = default)
    {
        var paged = await _data.BuscarPaginadoAsync(ClienteBusinessMapper.ToFiltroDataModel(filtro), cancellationToken);
        return new BusinessPagedResult<ClienteResponse>
        {
            Items = paged.Items.Select(m => ClienteBusinessMapper.ToResponse(m)).ToList(),
            PageNumber = paged.PageNumber,
            PageSize = paged.PageSize,
            TotalRecords = paged.TotalRecords
        };
    }

    public async Task<ClienteResponse> ActualizarClienteAsync(ActualizarClienteRequest request, string? modificadoPorUsuario = null, CancellationToken cancellationToken = default)
    {
        var errors = ClienteValidator.ValidarActualizacion(request);
        if (errors.Count > 0)
            throw new ValidationException("Error al actualizar cliente", errors);

        var actual = await DatabaseOperationHelper.ExecuteValidationQueryAsync(
            _logger,
            "obtener cliente para actualizar",
            ct => _data.ObtenerPorIdAsync(request.IdCliente, ct),
            cancellationToken);
        if (actual is null)
            throw new NotFoundException($"Cliente con ID {request.IdCliente} no encontrado.");

        var existeCorreo = await DatabaseOperationHelper.ExecuteValidationQueryAsync(
            _logger,
            "validar correo duplicado (actualizar)",
            ct => _data.ExisteCorreoCualquierEstadoAsync(request.Correo, request.IdCliente, ct),
            cancellationToken);
        if (existeCorreo)
            throw new ConflictException("Ya existe otro cliente con ese correo.");

        var existeIdentificacion = await DatabaseOperationHelper.ExecuteValidationQueryAsync(
            _logger,
            "validar identificación duplicada (actualizar)",
            ct => _data.ExisteNumeroIdentificacionCualquierEstadoAsync(request.NumeroIdentificacion, request.IdCliente, ct),
            cancellationToken);
        if (existeIdentificacion)
            throw new ConflictException("Ya existe otro cliente con ese número de identificación.");

        var model = ClienteBusinessMapper.ToDataModel(request);
        model.ModificadoPorUsuario = string.IsNullOrWhiteSpace(modificadoPorUsuario) ? null : modificadoPorUsuario.Trim();

        await DatabaseOperationHelper.ExecutePersistAsync(
            _logger,
            "actualizar cliente",
            async ct =>
            {
                await _data.ActualizarAsync(model, ct);
                return true;
            },
            cancellationToken);

        var actualizado = await DatabaseOperationHelper.ExecuteValidationQueryAsync(
            _logger,
            "obtener cliente actualizado",
            ct => _data.ObtenerPorIdAsync(request.IdCliente, ct),
            cancellationToken)
            ?? throw new NotFoundException($"Cliente con ID {request.IdCliente} no encontrado.");

        return ClienteBusinessMapper.ToResponse(actualizado, Array.Empty<string>());
    }

    public async Task<BookingClienteIdResponse> ObtenerOCrearClienteBookingAsync(
        BookingObtenerOCrearClienteRequest request,
        CancellationToken cancellationToken = default)
    {
        var numero = request.NumeroIdentificacion.Trim();
        _logger.LogInformation("ObtenerOCrearClienteBooking: buscando por identificación {Numero}", numero);

        var existente = await DatabaseOperationHelper.ExecuteValidationQueryAsync(
            _logger,
            "buscar cliente por identificación (booking)",
            ct => _data.ObtenerPorIdentificacionAsync(numero, ct),
            cancellationToken);
        if (existente is not null)
        {
            _logger.LogInformation("ObtenerOCrearClienteBooking: cliente existente Id={IdCliente}, actualizando", existente.IdCliente);
            var actualizar = new ActualizarClienteRequest
            {
                IdCliente = existente.IdCliente,
                TipoIdentificacion = request.TipoIdentificacion.Trim().ToUpperInvariant(),
                NumeroIdentificacion = numero,
                Nombres = request.Nombres.Trim(),
                Apellidos = request.Apellidos.Trim(),
                Correo = request.Correo.Trim(),
                Telefono = request.Telefono.Trim(),
                Direccion = string.IsNullOrWhiteSpace(existente.Direccion) ? "Booking" : existente.Direccion,
                ServicioOrigen = "BOOKING_V2"
            };
            var actualizado = await ActualizarClienteAsync(actualizar, "BOOKING_V2", cancellationToken);
            return new BookingClienteIdResponse { IdCliente = actualizado.IdCliente };
        }

        _logger.LogInformation("ObtenerOCrearClienteBooking: cliente no existe, creando nuevo");
        var (n1, n2) = BookingNombreHelper.Dividir(request.Nombres);
        var (a1, a2) = BookingNombreHelper.Dividir(request.Apellidos);
        var crear = new CrearClienteRequest
        {
            TipoIdentificacion = request.TipoIdentificacion.Trim().ToUpperInvariant(),
            NumeroIdentificacion = numero,
            Nombres = string.IsNullOrWhiteSpace(n2) ? n1 : $"{n1} {n2}".Trim(),
            Apellidos = string.IsNullOrWhiteSpace(a2) ? a1 : $"{a1} {a2}".Trim(),
            Correo = request.Correo.Trim(),
            Telefono = request.Telefono.Trim(),
            Direccion = "Booking",
            ServicioOrigen = "BOOKING_V2"
        };
        var creado = await CrearClienteAsync(crear, "BOOKING_V2", cancellationToken);
        return new BookingClienteIdResponse { IdCliente = creado.IdCliente };
    }

    public async Task<OperationResult> InactivarClienteAsync(int idCliente, string usuarioEjecutor, bool forzar = false, CancellationToken cancellationToken = default)
    {
        _ = forzar;
        var actual = await _data.ObtenerPorIdAsync(idCliente, cancellationToken);
        if (actual is null)
            throw new NotFoundException($"Cliente con ID {idCliente} no encontrado.");

        if (!ClienteEstados.EsActivo(actual.Estado) || actual.EsEliminado)
            return OperationResult.Fail("El cliente ya está inactivo.");

        var usuario = string.IsNullOrWhiteSpace(usuarioEjecutor) ? "sistema" : usuarioEjecutor.Trim();
        await _data.InactivarAsync(idCliente, usuario, cancellationToken);
        return OperationResult.Ok("Cliente inactivado correctamente.");
    }
}
