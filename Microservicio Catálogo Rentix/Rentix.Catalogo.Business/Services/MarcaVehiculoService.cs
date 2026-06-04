using Rentix.Catalogo.Business.Common;
using Rentix.Catalogo.Business.DTOs.MarcaVehiculo;
using Rentix.Catalogo.Business.Exceptions;
using Rentix.Catalogo.Business.Interfaces;
using Rentix.Catalogo.Business.Mappers;
using Rentix.Catalogo.Business.Validators;
using Rentix.Catalogo.DataManagement.Interfaces;

namespace Rentix.Catalogo.Business.Services;

public class MarcaVehiculoService : IMarcaVehiculoService
{
    private readonly IMarcaVehiculoDataService _data;

    public MarcaVehiculoService(IMarcaVehiculoDataService data) => _data = data;

    public async Task<MarcaVehiculoResponse> CrearMarcaAsync(CrearMarcaVehiculoRequest request, CancellationToken cancellationToken = default)
    {
        var errors = MarcaVehiculoValidator.ValidarCreacion(request);
        if (errors.Count > 0)
            throw new ValidationException("Error al crear marca", errors);

        if (await _data.ExisteNombreNormalizadoAsync(request.NombreMarca, null, cancellationToken))
            throw new ConflictException("Ya existe una marca con ese nombre.");

        if (await _data.ExisteCodigoNormalizadoAsync(request.CodigoMarca, null, cancellationToken))
            throw new ConflictException("Ya existe una marca con ese código.");

        var result = await _data.CrearAsync(request.ToDataModel(), cancellationToken);
        return result.ToResponse();
    }

    public async Task<MarcaVehiculoResponse?> ObtenerPorIdAsync(int idMarca, CancellationToken cancellationToken = default)
    {
        var r = await _data.ObtenerPorIdAsync(idMarca, cancellationToken);
        return r?.ToResponse();
    }

    public async Task<IEnumerable<MarcaVehiculoResponse>> ListarMarcasAsync(bool soloActivos = false, CancellationToken cancellationToken = default)
    {
        var list = await _data.ListarAsync(soloActivos, cancellationToken);
        return list.Select(x => x.ToResponse());
    }

    public async Task<OperationResult> ActualizarMarcaAsync(ActualizarMarcaVehiculoRequest request, CancellationToken cancellationToken = default)
    {
        var errors = MarcaVehiculoValidator.ValidarActualizacion(request);
        if (errors.Count > 0)
            throw new ValidationException("Error al actualizar marca", errors);

        var marca = await _data.ObtenerPorIdAsync(request.IdMarca, cancellationToken);
        if (marca == null)
            throw new NotFoundException($"Marca con ID {request.IdMarca} no encontrada.");

        if (await _data.ExisteNombreNormalizadoAsync(request.NombreMarca, request.IdMarca, cancellationToken))
            throw new ConflictException("Ya existe otra marca con ese nombre.");

        if (await _data.ExisteCodigoNormalizadoAsync(request.CodigoMarca, request.IdMarca, cancellationToken))
            throw new ConflictException("Ya existe otra marca con ese código.");

        await _data.ActualizarAsync(request.ToDataModel(), cancellationToken);
        return OperationResult.Ok("Marca actualizada exitosamente.");
    }

    public async Task<OperationResult> InactivarMarcaAsync(int idMarca, bool forzar, CancellationToken cancellationToken = default)
    {
        var marca = await _data.ObtenerPorIdAsync(idMarca, cancellationToken);
        if (marca == null)
            throw new NotFoundException($"Marca con ID {idMarca} no encontrada.");

        if (!forzar)
        {
            var n = await _data.ContarVehiculosNoInactivosPorMarcaAsync(idMarca, cancellationToken);
            if (n > 0)
            {
                return OperationResult.Fail(
                    $"Existen {n} vehículo(s) asociado(s) que no están inactivos (INA). Use forzar=true para inactivar la marca.");
            }
        }

        await _data.InactivarAsync(idMarca, cancellationToken);
        return OperationResult.Ok("Marca inactivada correctamente.");
    }
}
