using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.MarcaVehiculo;
using MicroservicioAutosBusiness.Exceptions;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosBusiness.Mappers;
using MicroservicioAutosBusiness.Validators;
using MicroservicioAutosDataManagement.Interfaces;

namespace MicroservicioAutosBusiness.Services
{
    public class MarcaVehiculoService : IMarcaVehiculoService
    {
        private readonly IMarcaVehiculoDataService _marcaDataService;

        public MarcaVehiculoService(IMarcaVehiculoDataService marcaDataService)
        {
            _marcaDataService = marcaDataService;
        }

        public async Task<MarcaVehiculoResponse> CrearMarcaAsync(CrearMarcaVehiculoRequest request, CancellationToken cancellationToken = default)
        {
            var errors = MarcaVehiculoValidator.ValidarCreacion(request);
            if (errors.Count > 0) throw new ValidationException("Error al crear marca", errors);

            if (await _marcaDataService.ExisteNombreNormalizadoAsync(request.NombreMarca, null, cancellationToken))
                throw new ConflictException("Ya existe una marca con ese nombre.");

            var result = await _marcaDataService.CrearAsync(request.ToDataModel(), cancellationToken);
            return result.ToResponse();
        }

        public async Task<OperationResult> ActualizarMarcaAsync(ActualizarMarcaVehiculoRequest request, CancellationToken cancellationToken = default)
        {
            var errors = MarcaVehiculoValidator.ValidarActualizacion(request);
            if (errors.Count > 0) throw new ValidationException("Error al actualizar marca", errors);

            var marca = await _marcaDataService.ObtenerPorIdAsync(request.IdMarca, cancellationToken);
            if (marca == null) throw new NotFoundException($"Marca con ID {request.IdMarca} no encontrada.");

            if (await _marcaDataService.ExisteNombreNormalizadoAsync(request.NombreMarca, request.IdMarca, cancellationToken))
                throw new ConflictException("Ya existe otra marca con ese nombre.");

            await _marcaDataService.ActualizarAsync(request.ToDataModel(), cancellationToken);
            return OperationResult.Ok("Marca actualizada exitosamente.");
        }

        public async Task<MarcaVehiculoResponse?> ObtenerPorIdAsync(int idMarca, CancellationToken cancellationToken = default)
        {
            var result = await _marcaDataService.ObtenerPorIdAsync(idMarca, cancellationToken);
            return result?.ToResponse();
        }

        public async Task<IEnumerable<MarcaVehiculoResponse>> ListarMarcasAsync(bool soloActivos = false, CancellationToken cancellationToken = default)
        {
            var results = await _marcaDataService.ListarAsync(soloActivos, cancellationToken);
            return results.Select(x => x.ToResponse());
        }

        public async Task<OperationResult> InactivarMarcaAsync(int idMarca, bool forzar, CancellationToken cancellationToken = default)
        {
            var marca = await _marcaDataService.ObtenerPorIdAsync(idMarca, cancellationToken);
            if (marca == null) throw new NotFoundException($"Marca con ID {idMarca} no encontrada.");

            if (!forzar)
            {
                var n = await _marcaDataService.ContarVehiculosOperativosPorMarcaAsync(idMarca, cancellationToken);
                if (n > 0)
                {
                    return OperationResult.Fail(
                        $"Existen {n} vehículo(s) operativo(s) con esta marca. Use forzar=true para inactivar la marca.");
                }
            }

            await _marcaDataService.InactivarAsync(idMarca, cancellationToken);
            return OperationResult.Ok("Marca inactivada correctamente.");
        }
    }
}
