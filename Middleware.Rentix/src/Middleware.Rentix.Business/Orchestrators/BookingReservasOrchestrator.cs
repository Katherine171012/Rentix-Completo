using Microsoft.Extensions.Logging;
using Middleware.Rentix.Business.Booking.Common;
using Middleware.Rentix.Business.Booking.Dtos;
using Middleware.Rentix.Business.Clients.Http;
using Middleware.Rentix.Business.Validation;

namespace Middleware.Rentix.Business.Orchestrators;

public sealed class BookingReservasOrchestrator : IBookingReservasOrchestrator
{
    private readonly IReservasBookingRestClient _reservas;
    private readonly ICatalogoBookingRestClient _catalogo;
    private readonly ILocalizacionesBookingRestClient _localizaciones;
    private readonly IClientesInternoRestClient _clientes;
    private readonly ILogger<BookingReservasOrchestrator> _logger;

    public BookingReservasOrchestrator(
        IReservasBookingRestClient reservas,
        ICatalogoBookingRestClient catalogo,
        ILocalizacionesBookingRestClient localizaciones,
        IClientesInternoRestClient clientes,
        ILogger<BookingReservasOrchestrator> logger)
    {
        _reservas = reservas;
        _catalogo = catalogo;
        _localizaciones = localizaciones;
        _clientes = clientes;
        _logger = logger;
    }

    public Task<DownstreamResult<BookingDisponibilidadDataDto>> VerificarDisponibilidadAsync(
        int idVehiculo,
        int idLocalizacion,
        string fechaRecogida,
        string fechaDevolucion,
        CancellationToken cancellationToken = default)
    {
        BookingFechaValidator.ValidarRangoRecogidaDevolucion(fechaRecogida, fechaDevolucion);
        return _reservas.VerificarDisponibilidadAsync(idVehiculo, idLocalizacion, fechaRecogida, fechaDevolucion, cancellationToken);
    }

    public async Task<DownstreamResult<BookingCrearReservaDataDto>> CrearReservaAsync(
        BookingCrearReservaRequestDto request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        BookingFechaValidator.ValidarReserva(new BookingCrearReservaFechas
        {
            FechaInicio = request.FechaInicio,
            FechaFin = request.FechaFin,
            HoraInicio = request.HoraInicio,
            HoraFin = request.HoraFin
        });

        _logger.LogInformation(
            "CrearReserva: inicio IdVehiculo={IdVehiculo} LocRecogida={LocRecogida} LocDevolucion={LocDevolucion}",
            request.IdVehiculo,
            request.IdLocalizacionRecogida,
            request.IdLocalizacionDevolucion);

        _logger.LogInformation("CrearReserva: llamando Catálogo vehículo {IdVehiculo}", request.IdVehiculo);
        var vehiculo = await _catalogo.ObtenerVehiculoAsync(request.IdVehiculo, cancellationToken);
        _logger.LogInformation("CrearReserva: Catálogo vehículo terminó StatusCode={StatusCode}", vehiculo.StatusCode);
        if (!vehiculo.IsSuccess)
            return DownstreamResult<BookingCrearReservaDataDto>.Fail(vehiculo.StatusCode, vehiculo.Mensaje, vehiculo.Errors);

        var mismaLocalizacion = request.IdLocalizacionRecogida == request.IdLocalizacionDevolucion;

        _logger.LogInformation(
            "CrearReserva: llamando Localizaciones recogida Id={IdLocalizacion} (mismaQueDevolucion={Misma})",
            request.IdLocalizacionRecogida,
            mismaLocalizacion);

        var locRecogida = await _localizaciones.ObtenerAsync(request.IdLocalizacionRecogida, cancellationToken);
        _logger.LogInformation(
            "CrearReserva: Localizaciones recogida terminó StatusCode={StatusCode}",
            locRecogida.StatusCode);

        if (!locRecogida.IsSuccess)
            return DownstreamResult<BookingCrearReservaDataDto>.Fail(locRecogida.StatusCode, locRecogida.Mensaje, locRecogida.Errors);

        DownstreamResult<BookingLocalizacionDetalleDataDto> locDevolucion;
        if (mismaLocalizacion)
        {
            _logger.LogInformation(
                "CrearReserva: omitiendo segunda llamada a Localizaciones (recogida y devolución Id={Id})",
                request.IdLocalizacionRecogida);
            locDevolucion = locRecogida;
        }
        else
        {
            _logger.LogInformation(
                "CrearReserva: llamando Localizaciones devolución Id={IdLocalizacion}",
                request.IdLocalizacionDevolucion);
            locDevolucion = await _localizaciones.ObtenerAsync(request.IdLocalizacionDevolucion, cancellationToken);
            _logger.LogInformation(
                "CrearReserva: Localizaciones devolución terminó StatusCode={StatusCode}",
                locDevolucion.StatusCode);
        }

        if (!locDevolucion.IsSuccess)
            return DownstreamResult<BookingCrearReservaDataDto>.Fail(locDevolucion.StatusCode, locDevolucion.Mensaje, locDevolucion.Errors);

        _logger.LogInformation(
            "CrearReserva: llamando Reservas VerificarDisponibilidad (gRPC si está habilitado) Vehiculo={IdVehiculo}",
            request.IdVehiculo);

        var disponibilidad = await _reservas.VerificarDisponibilidadAsync(
            request.IdVehiculo,
            request.IdLocalizacionRecogida,
            request.FechaInicio,
            request.FechaFin,
            cancellationToken);

        _logger.LogInformation(
            "CrearReserva: VerificarDisponibilidad terminó StatusCode={StatusCode}",
            disponibilidad.StatusCode);

        if (!disponibilidad.IsSuccess)
            return DownstreamResult<BookingCrearReservaDataDto>.Fail(disponibilidad.StatusCode, disponibilidad.Mensaje, disponibilidad.Errors);

        if (disponibilidad.Data?.Disponibilidad.Disponible != true)
            return DownstreamResult<BookingCrearReservaDataDto>.Fail(409, "El vehículo no está disponible en las fechas solicitadas.");

        _logger.LogInformation("CrearReserva: resolviendo cliente en MS.Clientes");
        var idCliente = await _clientes.ObtenerOCrearClienteAsync(new ClienteUpsertRequest
        {
            Nombres = request.Cliente.Nombres,
            Apellidos = request.Cliente.Apellidos,
            TipoIdentificacion = request.Cliente.TipoIdentificacion,
            NumeroIdentificacion = request.Cliente.NumeroIdentificacion,
            Correo = request.Cliente.Correo,
            Telefono = request.Cliente.Telefono
        }, cancellationToken);
        _logger.LogInformation("CrearReserva: cliente resuelto IdCliente={IdCliente}", idCliente);

        var conductoresResueltos = new List<BookingConductorResueltoDto>();
        foreach (var conductor in request.Conductores)
        {
            cancellationToken.ThrowIfCancellationRequested();
            _logger.LogInformation(
                "CrearReserva: resolviendo conductor {NumeroIdentificacion}",
                conductor.NumeroIdentificacion);

            var idConductor = await _clientes.ObtenerOCrearConductorAsync(new ConductorUpsertRequest
            {
                Nombres = conductor.Nombres,
                Apellidos = conductor.Apellidos,
                TipoIdentificacion = conductor.TipoIdentificacion,
                NumeroIdentificacion = conductor.NumeroIdentificacion,
                Correo = conductor.Correo,
                Telefono = conductor.Telefono,
                FechaVencimientoLicencia = conductor.FechaVencimientoLicencia,
                EdadConductor = conductor.EdadConductor
            }, cancellationToken);

            conductoresResueltos.Add(new BookingConductorResueltoDto
            {
                IdConductor = idConductor,
                EsPrincipal = conductor.EsPrincipal
            });
        }

        var grpcContext = new BookingCrearReservaContext
        {
            IdCliente = idCliente,
            Conductores = conductoresResueltos,
            Vehiculo = new BookingVehiculoResumenDto
            {
                IdVehiculo = vehiculo.Data!.Vehiculo.IdVehiculo,
                CodigoInterno = vehiculo.Data.Vehiculo.CodigoInterno,
                Marca = vehiculo.Data.Vehiculo.Marca.Nombre,
                Modelo = vehiculo.Data.Vehiculo.Modelo
            }
        };

        _logger.LogInformation("CrearReserva: llamando Reservas CrearReserva (gRPC confirmación si está habilitado)");
        var resultado = await _reservas.CrearReservaAsync(request, grpcContext, cancellationToken);
        _logger.LogInformation("CrearReserva: finalizado StatusCode={StatusCode}", resultado.StatusCode);
        return resultado;
    }

    public async Task<DownstreamResult<BookingConsultaReservaDataDto>> ConsultarReservaAsync(
        string codigoReserva,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var reserva = await _reservas.ConsultarReservaAsync(codigoReserva, cancellationToken);
        if (!reserva.IsSuccess || reserva.Data is null)
            return reserva;

        if (string.IsNullOrWhiteSpace(reserva.Data.Vehiculo.Marca) || string.IsNullOrWhiteSpace(reserva.Data.Vehiculo.Modelo))
        {
            var vehiculo = await _catalogo.ObtenerVehiculoAsync(reserva.Data.Vehiculo.IdVehiculo, cancellationToken);
            if (vehiculo.IsSuccess && vehiculo.Data?.Vehiculo is not null)
            {
                reserva.Data.Vehiculo.CodigoInterno = vehiculo.Data.Vehiculo.CodigoInterno;
                reserva.Data.Vehiculo.Marca = vehiculo.Data.Vehiculo.Marca.Nombre;
                reserva.Data.Vehiculo.Modelo = vehiculo.Data.Vehiculo.Modelo;
            }
        }

        if (string.IsNullOrWhiteSpace(reserva.Data.LocalizacionRecogida.Nombre))
        {
            var loc = await _localizaciones.ObtenerAsync(reserva.Data.LocalizacionRecogida.IdLocalizacion, cancellationToken);
            if (loc.IsSuccess && loc.Data?.Localizacion is not null)
                reserva.Data.LocalizacionRecogida.Nombre = loc.Data.Localizacion.Nombre;
        }

        var mismaLocConsulta = reserva.Data.LocalizacionRecogida.IdLocalizacion == reserva.Data.LocalizacionDevolucion.IdLocalizacion;

        if (string.IsNullOrWhiteSpace(reserva.Data.LocalizacionDevolucion.Nombre))
        {
            if (mismaLocConsulta && !string.IsNullOrWhiteSpace(reserva.Data.LocalizacionRecogida.Nombre))
            {
                reserva.Data.LocalizacionDevolucion.Nombre = reserva.Data.LocalizacionRecogida.Nombre;
            }
            else
            {
                var loc = await _localizaciones.ObtenerAsync(reserva.Data.LocalizacionDevolucion.IdLocalizacion, cancellationToken);
                if (loc.IsSuccess && loc.Data?.Localizacion is not null)
                    reserva.Data.LocalizacionDevolucion.Nombre = loc.Data.Localizacion.Nombre;
            }
        }

        return reserva;
    }
}
