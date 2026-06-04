using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.CategoriaVehiculo;
using MicroservicioAutosBusiness.Exceptions;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosBusiness.Mappers;
using MicroservicioAutosBusiness.Validators;
using MicroservicioAutosDataManagement.Interfaces;

namespace MicroservicioAutosBusiness.Services
{
    public class CategoriaVehiculoService : ICategoriaVehiculoService
    {
        private readonly ICategoriaVehiculoDataService _categoriaDataService;

        public CategoriaVehiculoService(ICategoriaVehiculoDataService categoriaDataService)
        {
            _categoriaDataService = categoriaDataService;
        }

        public async Task<CategoriaVehiculoResponse> CrearCategoriaAsync(CrearCategoriaVehiculoRequest request, CancellationToken cancellationToken = default)
        {
            var errors = CategoriaVehiculoValidator.ValidarCreacion(request);
            if (errors.Count > 0) throw new ValidationException("Error al crear categoría", errors);

            if (await _categoriaDataService.ExisteNombreNormalizadoAsync(request.NombreCategoria, null, cancellationToken))
                throw new ConflictException("Ya existe una categoría con ese nombre.");

            var result = await _categoriaDataService.CrearAsync(request.ToDataModel(), cancellationToken);
            return result.ToResponse();
        }

        public async Task<CategoriaVehiculoResponse?> ObtenerPorIdAsync(int idCategoria, CancellationToken cancellationToken = default)
        {
            var result = await _categoriaDataService.ObtenerPorIdAsync(idCategoria, cancellationToken);
            return result?.ToResponse();
        }

        public async Task<IEnumerable<CategoriaVehiculoResponse>> ListarCategoriasAsync(bool soloActivos = false, CancellationToken cancellationToken = default)
        {
            var results = await _categoriaDataService.ListarAsync(soloActivos, cancellationToken);
            return results.Select(x => x.ToResponse());
        }

        public async Task<OperationResult> ActualizarCategoriaAsync(ActualizarCategoriaVehiculoRequest request, CancellationToken cancellationToken = default)
        {
            var errors = CategoriaVehiculoValidator.ValidarActualizacion(request);
            if (errors.Count > 0) throw new ValidationException("Error al actualizar categoria", errors);

            var categoria = await _categoriaDataService.ObtenerPorIdAsync(request.IdCategoria, cancellationToken);
            if (categoria == null) throw new NotFoundException($"Categoria con ID {request.IdCategoria} no encontrada.");

            if (await _categoriaDataService.ExisteNombreNormalizadoAsync(request.NombreCategoria, request.IdCategoria, cancellationToken))
                throw new ConflictException("Ya existe otra categoría con ese nombre.");

            await _categoriaDataService.ActualizarAsync(request.ToDataModel(), cancellationToken);
            return OperationResult.Ok("Categoria actualizada exitosamente.");
        }

        public async Task<OperationResult> InactivarCategoriaAsync(int idCategoria, bool forzar, CancellationToken cancellationToken = default)
        {
            var categoria = await _categoriaDataService.ObtenerPorIdAsync(idCategoria, cancellationToken);
            if (categoria == null) throw new NotFoundException($"Categoría con ID {idCategoria} no encontrada.");

            if (!forzar)
            {
                var n = await _categoriaDataService.ContarVehiculosOperativosPorCategoriaAsync(idCategoria, cancellationToken);
                if (n > 0)
                {
                    return OperationResult.Fail(
                        $"Existen {n} vehículo(s) operativo(s) con esta categoría. Use forzar=true para inactivar la categoría.");
                }
            }

            await _categoriaDataService.InactivarAsync(idCategoria, cancellationToken);
            return OperationResult.Ok("Categoría inactivada correctamente.");
        }
    }
}
