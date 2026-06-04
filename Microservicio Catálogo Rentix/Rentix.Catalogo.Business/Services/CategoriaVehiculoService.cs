using Rentix.Catalogo.Business.Common;
using Rentix.Catalogo.Business.DTOs.CategoriaVehiculo;
using Rentix.Catalogo.Business.Exceptions;
using Rentix.Catalogo.Business.Interfaces;
using Rentix.Catalogo.Business.Mappers;
using Rentix.Catalogo.Business.Validators;
using Rentix.Catalogo.DataManagement.Interfaces;

namespace Rentix.Catalogo.Business.Services;

public class CategoriaVehiculoService : ICategoriaVehiculoService
{
    private readonly ICategoriaVehiculoDataService _data;

    public CategoriaVehiculoService(ICategoriaVehiculoDataService data) => _data = data;

    public async Task<CategoriaVehiculoResponse> CrearCategoriaAsync(CrearCategoriaVehiculoRequest request, CancellationToken cancellationToken = default)
    {
        var errors = CategoriaVehiculoValidator.ValidarCreacion(request);
        if (errors.Count > 0)
            throw new ValidationException("Error al crear categoría", errors);

        if (await _data.ExisteNombreNormalizadoAsync(request.NombreCategoria, null, cancellationToken))
            throw new ConflictException("Ya existe una categoría con ese nombre.");

        if (await _data.ExisteCodigoNormalizadoAsync(request.CodigoCategoria, null, cancellationToken))
            throw new ConflictException("Ya existe una categoría con ese código.");

        var result = await _data.CrearAsync(request.ToDataModel(), cancellationToken);
        return result.ToResponse();
    }

    public async Task<CategoriaVehiculoResponse?> ObtenerPorIdAsync(int idCategoria, CancellationToken cancellationToken = default)
    {
        var r = await _data.ObtenerPorIdAsync(idCategoria, cancellationToken);
        return r?.ToResponse();
    }

    public async Task<IEnumerable<CategoriaVehiculoResponse>> ListarCategoriasAsync(bool soloActivos = false, CancellationToken cancellationToken = default)
    {
        var list = await _data.ListarAsync(soloActivos, cancellationToken);
        return list.Select(x => x.ToResponse());
    }

    public async Task<OperationResult> ActualizarCategoriaAsync(ActualizarCategoriaVehiculoRequest request, CancellationToken cancellationToken = default)
    {
        var errors = CategoriaVehiculoValidator.ValidarActualizacion(request);
        if (errors.Count > 0)
            throw new ValidationException("Error al actualizar categoría", errors);

        var categoria = await _data.ObtenerPorIdAsync(request.IdCategoria, cancellationToken);
        if (categoria == null)
            throw new NotFoundException($"Categoría con ID {request.IdCategoria} no encontrada.");

        if (await _data.ExisteNombreNormalizadoAsync(request.NombreCategoria, request.IdCategoria, cancellationToken))
            throw new ConflictException("Ya existe otra categoría con ese nombre.");

        if (await _data.ExisteCodigoNormalizadoAsync(request.CodigoCategoria, request.IdCategoria, cancellationToken))
            throw new ConflictException("Ya existe otra categoría con ese código.");

        await _data.ActualizarAsync(request.ToDataModel(), cancellationToken);
        return OperationResult.Ok("Categoría actualizada exitosamente.");
    }

    public async Task<OperationResult> InactivarCategoriaAsync(int idCategoria, bool forzar, CancellationToken cancellationToken = default)
    {
        var categoria = await _data.ObtenerPorIdAsync(idCategoria, cancellationToken);
        if (categoria == null)
            throw new NotFoundException($"Categoría con ID {idCategoria} no encontrada.");

        if (!forzar)
        {
            var n = await _data.ContarVehiculosNoInactivosPorCategoriaAsync(idCategoria, cancellationToken);
            if (n > 0)
            {
                return OperationResult.Fail(
                    $"Existen {n} vehículo(s) asociado(s) que no están inactivos (INA). Use forzar=true para inactivar la categoría.");
            }
        }

        await _data.InactivarAsync(idCategoria, cancellationToken);
        return OperationResult.Ok("Categoría inactivada correctamente.");
    }
}
