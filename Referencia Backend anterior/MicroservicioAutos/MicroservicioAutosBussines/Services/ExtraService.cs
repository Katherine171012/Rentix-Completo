using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Extra;
using MicroservicioAutosBusiness.Exceptions;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosBusiness.Mappers;
using MicroservicioAutosBusiness.Validators;
using MicroservicioAutosDataManagement.Interfaces;

namespace MicroservicioAutosBusiness.Services
{
    public class ExtraService : IExtraService
    {
        private readonly IExtraDataService _extraDataService;

        public ExtraService(IExtraDataService extraDataService)
        {
            _extraDataService = extraDataService;
        }

        public async Task<ExtraResponse> CrearExtraAsync(CrearExtraRequest request, CancellationToken cancellationToken = default)
        {
            var errors = ExtraValidator.ValidarCreacion(request);
            if (errors.Count > 0) throw new ValidationException("Error al crear servicio extra", errors);

            if (await _extraDataService.ExisteCodigoNormalizadoAsync(request.CodigoExtra, null, cancellationToken))
                throw new ConflictException("Ya existe un extra con ese código.");

            if (await _extraDataService.ExisteNombreNormalizadoAsync(request.NombreExtra, null, cancellationToken))
                throw new ConflictException("Ya existe un extra con ese nombre.");

            var result = await _extraDataService.CrearAsync(request.ToDataModel(), cancellationToken);
            return result.ToResponse();
        }

        public async Task<OperationResult> ActualizarExtraAsync(ActualizarExtraRequest request, CancellationToken cancellationToken = default)
        {
            var errors = ExtraValidator.ValidarActualizacion(request);
            if (errors.Count > 0) throw new ValidationException("Error al actualizar servicio extra", errors);

            var extra = await _extraDataService.ObtenerPorIdAsync(request.IdExtra, cancellationToken);
            if (extra == null) throw new NotFoundException($"Servicio extra con ID {request.IdExtra} no encontrado.");

            if (await _extraDataService.ExisteNombreNormalizadoAsync(request.NombreExtra, request.IdExtra, cancellationToken))
                throw new ConflictException("Ya existe otro extra con ese nombre.");

            await _extraDataService.ActualizarAsync(request.ToDataModel(), cancellationToken);
            return OperationResult.Ok("Servicio extra actualizado exitosamente.");
        }

        public async Task<ExtraResponse?> ObtenerPorIdAsync(int idExtra, CancellationToken cancellationToken = default)
        {
            var result = await _extraDataService.ObtenerPorIdAsync(idExtra, cancellationToken);
            return result?.ToResponse();
        }

        public async Task<IEnumerable<ExtraResponse>> ListarExtrasAsync(bool soloActivos = false, CancellationToken cancellationToken = default)
        {
            var results = await _extraDataService.ListarAsync(soloActivos, cancellationToken);
            return results.Select(x => x.ToResponse());
        }

        public async Task<OperationResult> InactivarExtraAsync(int idExtra, CancellationToken cancellationToken = default)
        {
            var extra = await _extraDataService.ObtenerPorIdAsync(idExtra, cancellationToken);
            if (extra == null) throw new NotFoundException($"Servicio extra con ID {idExtra} no encontrado.");

            await _extraDataService.EliminarLogicoAsync(idExtra, cancellationToken);
            return OperationResult.Ok("Extra inactivado correctamente.");
        }
    }
}
