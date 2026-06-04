using Rentix.Catalogo.Business.Common;
using Rentix.Catalogo.Business.DTOs.Vehiculo;
using Rentix.Catalogo.Business.Exceptions;
using Rentix.Catalogo.Business.Interfaces;
using Rentix.Catalogo.Business.Mappers;
using Rentix.Catalogo.Business.Validators;
using Rentix.Catalogo.DataAccess.Constants;
using Rentix.Catalogo.DataManagement.Interfaces;

namespace Rentix.Catalogo.Business.Services;

public class VehiculoService : IVehiculoService
{
    private readonly IVehiculoDataService _vehiculos;
    private readonly IMarcaVehiculoDataService _marcas;
    private readonly ICategoriaVehiculoDataService _categorias;

    public VehiculoService(
        IVehiculoDataService vehiculos,
        IMarcaVehiculoDataService marcas,
        ICategoriaVehiculoDataService categorias)
    {
        _vehiculos = vehiculos;
        _marcas = marcas;
        _categorias = categorias;
    }

    public async Task<VehiculoResponse> CrearVehiculoAsync(CrearVehiculoRequest request, CancellationToken cancellationToken = default)
    {
        var errors = VehiculoValidator.ValidarCreacion(request);
        if (errors.Count > 0)
            throw new ValidationException("Error al crear vehículo", errors);

        var placaNorm = request.PlacaVehiculo.Trim().ToUpperInvariant();
        if (await _vehiculos.ExistePlacaCualquierEstadoAsync(placaNorm, null, cancellationToken))
            throw new ConflictException("Ya existe un vehículo con esa placa.");

        if (!string.IsNullOrWhiteSpace(request.CodigoInternoVehiculo))
        {
            var cod = request.CodigoInternoVehiculo.Trim().ToUpperInvariant();
            if (await _vehiculos.ExisteCodigoInternoCualquierEstadoAsync(cod, null, cancellationToken))
                throw new ConflictException("Ya existe un vehículo con ese código interno.");
        }

        await AsegurarMarcaCategoriaActivasAsync(request.IdMarca, request.IdCategoria, cancellationToken);

        var model = request.ToDataModel();
        var result = await _vehiculos.CrearAsync(model, cancellationToken);
        return result.ToResponse();
    }

    public async Task<VehiculoResponse> ObtenerPorIdAsync(int idVehiculo, CancellationToken cancellationToken = default)
    {
        var result = await _vehiculos.ObtenerPorIdAsync(idVehiculo, cancellationToken);
        if (result == null)
            throw new NotFoundException($"Vehículo con ID {idVehiculo} no encontrado.");
        return result.ToResponse();
    }

    public async Task<IEnumerable<VehiculoResponse>> ListarVehiculosAsync(
        bool soloActivos = false,
        bool inactivosAlFinal = true,
        CancellationToken cancellationToken = default)
    {
        var results = await _vehiculos.ListarAsync(soloActivos, inactivosAlFinal, cancellationToken);
        return results.Select(x => x.ToResponse());
    }

    public async Task<BusinessPagedResult<VehiculoResponse>> BuscarVehiculosAsync(VehiculoFiltroRequest filtro, CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrWhiteSpace(filtro.EstadoVehiculo))
        {
            var estado = VehiculoEstados.Normalizar(filtro.EstadoVehiculo);
            if (!VehiculoEstados.EsEstadoValido(estado))
            {
                throw new ValidationException(
                    "Error de validación en filtro de vehículos",
                    new[] { $"EstadoVehiculo inválido. Use {VehiculoEstados.Activo} o {VehiculoEstados.Inactivo}." });
            }

            filtro.EstadoVehiculo = estado;
        }

        var pagedResult = await _vehiculos.BuscarPaginadoAsync(filtro.ToDataModel(), cancellationToken);

        return new BusinessPagedResult<VehiculoResponse>
        {
            Items = pagedResult.Items.Select(x => x.ToResponse()).ToList(),
            PageNumber = pagedResult.PageNumber,
            PageSize = pagedResult.PageSize,
            TotalRecords = pagedResult.TotalRecords
        };
    }

    public async Task<OperationResult> ActualizarVehiculoAsync(
        ActualizarVehiculoRequest request,
        bool forzarCambioLocalizacion,
        CancellationToken cancellationToken = default)
    {
        request.EstadoVehiculo = VehiculoEstados.Normalizar(request.EstadoVehiculo);

        var errors = VehiculoValidator.ValidarActualizacion(request);
        if (errors.Count > 0)
            throw new ValidationException("Error al actualizar vehículo", errors);

        var vehiculo = await _vehiculos.ObtenerPorIdAsync(request.IdVehiculo, cancellationToken);
        if (vehiculo == null)
            throw new NotFoundException($"Vehículo con ID {request.IdVehiculo} no encontrado.");

        var placaRequest = request.PlacaVehiculo.Trim().ToUpperInvariant();
        var placaActual = vehiculo.PlacaVehiculo.Trim().ToUpperInvariant();
        if (!string.Equals(placaRequest, placaActual, StringComparison.Ordinal) &&
            await _vehiculos.ExistePlacaCualquierEstadoAsync(placaRequest, request.IdVehiculo, cancellationToken))
        {
            throw new ConflictException("Ya existe un vehículo con esa placa.");
        }

        if (request.KilometrajeActual < vehiculo.KilometrajeActual)
            throw new ValidationException("El kilometraje solo puede mantenerse o aumentar.", new[] { "El kilometraje indicado es menor al registrado." });

        await AsegurarMarcaCategoriaActivasAsync(request.IdMarca, request.IdCategoria, cancellationToken);

        _ = forzarCambioLocalizacion;

        await _vehiculos.ActualizarAsync(request.ToDataModel(), cancellationToken);
        return OperationResult.Ok("Vehiculo actualizado exitosamente.");
    }

    public async Task<OperationResult> InactivarVehiculoAsync(int idVehiculo, CancellationToken cancellationToken = default)
    {
        var vehiculo = await _vehiculos.ObtenerPorIdAsync(idVehiculo, cancellationToken);
        if (vehiculo == null)
            throw new NotFoundException($"Vehículo con ID {idVehiculo} no encontrado.");

        if (VehiculoEstados.EsInactivo(vehiculo.EstadoVehiculo))
            return OperationResult.Fail("El vehículo ya está inactivo.");

        await _vehiculos.EliminarLogicoAsync(idVehiculo, cancellationToken);
        return OperationResult.Ok("Vehículo inactivado correctamente.");
    }

    public async Task<OperationResult> ActivarVehiculoAsync(int idVehiculo, CancellationToken cancellationToken = default)
    {
        var vehiculo = await _vehiculos.ObtenerPorIdIgnorandoFiltroAsync(idVehiculo, cancellationToken);
        if (vehiculo == null)
            throw new NotFoundException($"Vehículo con ID {idVehiculo} no encontrado.");

        if (!VehiculoEstados.EsInactivo(vehiculo.EstadoVehiculo) && !vehiculo.EsEliminado)
            return OperationResult.Fail("El vehículo ya está activo.");

        await _vehiculos.ReactivarAsync(idVehiculo, cancellationToken);
        return OperationResult.Ok("Vehículo activado correctamente.");
    }

    private async Task AsegurarMarcaCategoriaActivasAsync(int idMarca, int idCategoria, CancellationToken cancellationToken)
    {
        var marca = await _marcas.ObtenerPorIdAsync(idMarca, cancellationToken);
        if (marca == null || marca.EsEliminado || !CatalogoEstados.EsActivo(marca.EstadoMarca))
            throw new ConflictException("La marca no existe, está inactiva o fue eliminada.");

        var categoria = await _categorias.ObtenerPorIdAsync(idCategoria, cancellationToken);
        if (categoria == null || categoria.EsEliminado || !CatalogoEstados.EsActivo(categoria.EstadoCategoria))
            throw new ConflictException("La categoría no existe, está inactiva o fue eliminada.");
    }
}
