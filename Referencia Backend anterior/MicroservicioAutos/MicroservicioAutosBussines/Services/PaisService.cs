using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Pais;
using MicroservicioAutosBusiness.Exceptions;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosBusiness.Mappers;
using MicroservicioAutosBusiness.Validators;
using MicroservicioAutosDataManagement.Interfaces;

namespace MicroservicioAutosBusiness.Services
{
    public class PaisService : IPaisService
    {
        private readonly IPaisDataService _paisDataService;

        public PaisService(IPaisDataService paisDataService)
        {
            _paisDataService = paisDataService;
        }

        public async Task<PaisResponse> CrearPaisAsync(CrearPaisRequest request, CancellationToken cancellationToken = default)
        {
            var errors = PaisValidator.ValidarCreacion(request);
            if (errors.Count > 0) throw new ValidationException("Error al crear país", errors);

            if (await _paisDataService.ExisteNombreNormalizadoAsync(request.NombrePais, null, cancellationToken))
                throw new ConflictException("Ya existe un país con ese nombre.");

            var result = await _paisDataService.CrearAsync(request.ToDataModel(), cancellationToken);
            return result.ToResponse();
        }

        public async Task<OperationResult> ActualizarPaisAsync(ActualizarPaisRequest request, CancellationToken cancellationToken = default)
        {
            var errors = PaisValidator.ValidarActualizacion(request);
            if (errors.Count > 0) throw new ValidationException("Error al actualizar país", errors);

            var pais = await _paisDataService.ObtenerPorIdAsync(request.IdPais, cancellationToken);
            if (pais == null) throw new NotFoundException($"País con ID {request.IdPais} no encontrado.");

            if (await _paisDataService.ExisteNombreNormalizadoAsync(request.NombrePais, request.IdPais, cancellationToken))
                throw new ConflictException("Ya existe otro país con ese nombre.");

            await _paisDataService.ActualizarAsync(request.ToDataModel(), cancellationToken);
            return OperationResult.Ok("País actualizado exitosamente.");
        }

        public async Task<PaisResponse?> ObtenerPorIdAsync(int idPais, CancellationToken cancellationToken = default)
        {
            var result = await _paisDataService.ObtenerPorIdAsync(idPais, cancellationToken);
            return result?.ToResponse();
        }

        public async Task<IEnumerable<PaisResponse>> ListarPaisesAsync(bool soloActivos = false, CancellationToken cancellationToken = default)
        {
            var results = await _paisDataService.ListarAsync(soloActivos, cancellationToken);
            return results.Select(x => x.ToResponse());
        }

        public async Task<OperationResult> InactivarPaisAsync(int idPais, bool forzar, CancellationToken cancellationToken = default)
        {
            var pais = await _paisDataService.ObtenerPorIdAsync(idPais, cancellationToken);
            if (pais == null) throw new NotFoundException($"País con ID {idPais} no encontrado.");

            if (!forzar)
            {
                var n = await _paisDataService.ContarCiudadesCatalogoActivasPorPaisAsync(idPais, cancellationToken);
                if (n > 0)
                {
                    return OperationResult.Fail(
                        $"Existen {n} ciudad(es) activa(s) vinculadas. Confirme con forzar=true para inactivar el país.");
                }
            }

            await _paisDataService.InactivarAsync(idPais, cancellationToken);
            return OperationResult.Ok("País inactivado correctamente.");
        }
    }
}
