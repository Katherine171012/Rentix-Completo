using Rentix.Clientes.Business.Common;

using Rentix.Clientes.Business.DTOs.Booking;
using Rentix.Clientes.Business.DTOs.Conductor;

using Rentix.Clientes.Business.Exceptions;

using Rentix.Clientes.Business.Helpers;

using Rentix.Clientes.Business.Interfaces;

using Rentix.Clientes.Business.Mappers;

using Rentix.Clientes.Business.Validators;

using Rentix.Clientes.DataAccess.Constants;

using Rentix.Clientes.DataManagement.Interfaces;
using Rentix.Clientes.DataManagement.Models;



namespace Rentix.Clientes.Business.Services;



public class ConductorService : IConductorService

{

    private readonly IConductorDataService _data;



    public ConductorService(IConductorDataService data) => _data = data;



    public async Task<ConductorResponse> CrearConductorAsync(CrearConductorRequest request, CancellationToken cancellationToken = default)

    {

        var errors = ConductorValidator.ValidarCreacion(request);

        if (errors.Count > 0)

            throw new ValidationException("Error al crear conductor", errors);



        var advertencias = new List<string>();

        if (ConductorValidator.LicenciaEstaVencida(request.FechaVencimientoLicencia))

            advertencias.Add("La licencia de conducir está vencida; registre la renovación cuando corresponda.");



        var idNorm = request.NumeroIdentificacion.Trim().ToUpperInvariant();

        if (await _data.ExisteNumeroIdentificacionCualquierEstadoAsync(idNorm, null, cancellationToken))

            throw new ConflictException($"Ya existe un conductor con la identificación {idNorm}.");



        var licNorm = request.NumeroLicencia.Trim().ToUpperInvariant();

        if (await _data.ExisteNumeroLicenciaCualquierEstadoAsync(licNorm, null, cancellationToken))

            throw new ConflictException($"Ya existe un conductor con la licencia {licNorm}.");



        if (!string.IsNullOrWhiteSpace(request.CodigoConductor) &&

            await _data.ExisteCodigoCualquierEstadoAsync(request.CodigoConductor.Trim(), null, cancellationToken))

            throw new ConflictException("Ya existe un conductor con ese código.");



        var model = ConductorBusinessMapper.ToDataModel(request);

        model.NumeroIdentificacion = idNorm;

        model.NumeroLicencia = licNorm;



        var result = await _data.CrearAsync(model, cancellationToken);

        return ConductorBusinessMapper.ToResponse(result, advertencias);

    }



    public async Task<ConductorResponse?> ObtenerPorIdAsync(int idConductor, CancellationToken cancellationToken = default)

    {

        var r = await _data.ObtenerPorIdAsync(idConductor, cancellationToken);

        return r is null ? null : ConductorBusinessMapper.ToResponse(r);

    }



    public async Task<IEnumerable<ConductorResponse>> ListarConductoresAsync(bool soloActivos = false, bool inactivosAlFinal = true, CancellationToken cancellationToken = default)

    {

        var list = await _data.ListarAsync(soloActivos, inactivosAlFinal, cancellationToken);

        return list.Select(m => ConductorBusinessMapper.ToResponse(m));

    }



    public async Task<BusinessPagedResult<ConductorResponse>> BuscarConductoresAsync(ConductorFiltroRequest filtro, CancellationToken cancellationToken = default)

    {

        var paged = await _data.BuscarPaginadoAsync(ConductorBusinessMapper.ToFiltroDataModel(filtro), cancellationToken);

        return new BusinessPagedResult<ConductorResponse>

        {

            Items = paged.Items.Select(m => ConductorBusinessMapper.ToResponse(m)).ToList(),

            PageNumber = paged.PageNumber,

            PageSize = paged.PageSize,

            TotalRecords = paged.TotalRecords

        };

    }



    public async Task<ConductorResponse> ActualizarConductorAsync(ActualizarConductorRequest request, CancellationToken cancellationToken = default)

    {

        var errors = ConductorValidator.ValidarActualizacion(request);

        if (errors.Count > 0)

            throw new ValidationException("Error al actualizar conductor", errors);



        var conductor = await _data.ObtenerPorIdAsync(request.IdConductor, cancellationToken);

        if (conductor is null)

            throw new NotFoundException($"Conductor con ID {request.IdConductor} no encontrado.");



        var advertencias = new List<string>();

        if (ConductorValidator.LicenciaEstaVencida(request.FechaVencimientoLicencia))

            advertencias.Add("La licencia de conducir está vencida; registre la renovación cuando corresponda.");



        var licNueva = request.NumeroLicencia.Trim().ToUpperInvariant();

        if (!string.Equals(licNueva, conductor.NumeroLicencia.Trim(), StringComparison.OrdinalIgnoreCase) &&

            await _data.ExisteNumeroLicenciaCualquierEstadoAsync(licNueva, request.IdConductor, cancellationToken))

            throw new ConflictException($"Ya existe otro conductor con la licencia {licNueva}.");



        var model = ConductorBusinessMapper.ToDataModel(request);

        await _data.ActualizarAsync(model, cancellationToken);



        var actualizado = await _data.ObtenerPorIdAsync(request.IdConductor, cancellationToken)

            ?? throw new NotFoundException($"Conductor con ID {request.IdConductor} no encontrado.");

        return ConductorBusinessMapper.ToResponse(actualizado, advertencias);

    }



    public async Task<BookingConductorIdResponse> ObtenerOCrearConductorBookingAsync(
        BookingObtenerOCrearConductorRequest request,
        CancellationToken cancellationToken = default)
    {
        var idNorm = request.NumeroIdentificacion.Trim().ToUpperInvariant();
        var licNorm = idNorm;

        var existente = await BuscarConductorBookingAsync(idNorm, licNorm, cancellationToken);
        if (existente is not null)
        {
            await SincronizarConductorBookingAsync(existente, request, licNorm, cancellationToken);
            return new BookingConductorIdResponse { IdConductor = existente.IdConductor };
        }

        var (n1, n2) = BookingNombreHelper.Dividir(request.Nombres);
        var (a1, a2) = BookingNombreHelper.Dividir(request.Apellidos);
        var crear = new CrearConductorRequest
        {
            TipoIdentificacion = request.TipoIdentificacion.Trim().ToUpperInvariant(),
            NumeroIdentificacion = idNorm,
            ConNombre1 = n1,
            ConNombre2 = n2,
            ConApellido1 = a1,
            ConApellido2 = a2,
            NumeroLicencia = licNorm,
            FechaVencimientoLicencia = request.FechaVencimientoLicencia,
            EdadConductor = request.EdadConductor,
            ConTelefono = request.Telefono.Trim(),
            ConCorreo = request.Correo.Trim(),
            OrigenRegistro = "BOOKING_V2",
            CreadoPorUsuario = "BOOKING_V2"
        };

        try
        {
            var creado = await CrearConductorAsync(crear, cancellationToken);
            return new BookingConductorIdResponse { IdConductor = creado.IdConductor };
        }
        catch (ConflictException)
        {
            var resuelto = await BuscarConductorBookingAsync(idNorm, licNorm, cancellationToken);
            if (resuelto is not null)
                return new BookingConductorIdResponse { IdConductor = resuelto.IdConductor };

            throw;
        }
    }

    private async Task<ConductorDataModel?> BuscarConductorBookingAsync(
        string idNorm,
        string licNorm,
        CancellationToken cancellationToken)
    {
        var porIdentificacion = await _data.ObtenerPorIdentificacionAsync(idNorm, cancellationToken);
        if (porIdentificacion is not null)
            return porIdentificacion;

        return await _data.ObtenerPorLicenciaAsync(licNorm, cancellationToken);
    }

    private async Task SincronizarConductorBookingAsync(
        ConductorDataModel existente,
        BookingObtenerOCrearConductorRequest request,
        string licenciaSolicitada,
        CancellationToken cancellationToken)
    {
        var (n1, n2) = BookingNombreHelper.Dividir(request.Nombres);
        var (a1, a2) = BookingNombreHelper.Dividir(request.Apellidos);

        var licenciaFinal = existente.NumeroLicencia;
        if (string.Equals(licenciaSolicitada, existente.NumeroLicencia, StringComparison.OrdinalIgnoreCase))
        {
            licenciaFinal = licenciaSolicitada;
        }
        else
        {
            var porLicencia = await _data.ObtenerPorLicenciaAsync(licenciaSolicitada, cancellationToken);
            if (porLicencia is null || porLicencia.IdConductor == existente.IdConductor)
                licenciaFinal = licenciaSolicitada;
        }

        existente.ConNombre1 = n1;
        existente.ConNombre2 = n2;
        existente.ConApellido1 = a1;
        existente.ConApellido2 = a2;
        existente.NumeroLicencia = licenciaFinal;
        existente.FechaVencimientoLicencia = request.FechaVencimientoLicencia;
        existente.EdadConductor = request.EdadConductor;
        existente.ConTelefono = request.Telefono.Trim();
        existente.ConCorreo = request.Correo.Trim();
        existente.ModificadoPorUsuario = "BOOKING_V2";
        await _data.ActualizarAsync(existente, cancellationToken);
    }

    public async Task<OperationResult> InactivarConductorAsync(int idConductor, string? usuarioEjecutor = null, CancellationToken cancellationToken = default)

    {

        var conductor = await _data.ObtenerPorIdAsync(idConductor, cancellationToken);

        if (conductor is null)

            throw new NotFoundException($"Conductor con ID {idConductor} no encontrado.");



        if (!ClienteEstados.EsActivo(conductor.EstadoConductor) || conductor.EsEliminado)

            return OperationResult.Fail("El conductor ya está inactivo.");



        var usuario = string.IsNullOrWhiteSpace(usuarioEjecutor) ? "sistema" : usuarioEjecutor.Trim();

        await _data.InactivarAsync(idConductor, usuario, cancellationToken);

        return OperationResult.Ok("Conductor inactivado correctamente.");

    }

}

