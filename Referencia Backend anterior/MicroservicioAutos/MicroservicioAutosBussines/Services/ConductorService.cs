using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Conductor;
using MicroservicioAutosBusiness.Exceptions;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosBusiness.Mappers;
using MicroservicioAutosBusiness.Validators;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Interfaces;

namespace MicroservicioAutosBusiness.Services
{
    public class ConductorService : IConductorService
    {
        private readonly IConductorDataService _conductorDataService;

        public ConductorService(IConductorDataService conductorDataService)
        {
            _conductorDataService = conductorDataService;
        }

        public async Task<ConductorResponse> CrearConductorAsync(CrearConductorRequest request, CancellationToken cancellationToken = default)
        {
            var errors = ConductorValidator.ValidarCreacion(request);
            if (errors.Count > 0) throw new ValidationException("Error al crear conductor", errors);

            var advertencias = new List<string>();
            if (ConductorValidator.LicenciaEstaVencida(request.FechaVencimientoLicencia))
                advertencias.Add("La licencia de conducir está vencida; registre la renovación cuando corresponda.");

            var idNorm = request.NumeroIdentificacion.Trim().ToUpperInvariant();
            if (await _conductorDataService.ExisteNumeroIdentificacionCualquierEstadoAsync(idNorm, null, cancellationToken))
                throw new ConflictException($"Ya existe un conductor con la identificación {idNorm}.");

            var licNorm = request.NumeroLicencia.Trim().ToUpperInvariant();
            if (await _conductorDataService.ExisteNumeroLicenciaCualquierEstadoAsync(licNorm, null, cancellationToken))
                throw new ConflictException($"Ya existe un conductor con la licencia {licNorm}.");

            var model = request.ToDataModel();
            if (string.IsNullOrWhiteSpace(model.OrigenRegistro))
                model.OrigenRegistro = "API";

            var result = await _conductorDataService.CrearAsync(model, cancellationToken);
            return result.ToResponse(advertencias);
        }

        public async Task<ConductorResponse> ActualizarConductorAsync(ActualizarConductorRequest request, CancellationToken cancellationToken = default)
        {
            var errors = ConductorValidator.ValidarActualizacion(request);
            if (errors.Count > 0) throw new ValidationException("Error al actualizar conductor", errors);

            var conductor = await _conductorDataService.ObtenerPorIdAsync(request.IdConductor, cancellationToken);
            if (conductor == null) throw new NotFoundException($"Conductor con ID {request.IdConductor} no encontrado.");

            var advertencias = new List<string>();
            if (ConductorValidator.LicenciaEstaVencida(request.FechaVencimientoLicencia))
                advertencias.Add("La licencia de conducir está vencida; registre la renovación cuando corresponda.");

            var licNueva = request.NumeroLicencia.Trim().ToUpperInvariant();
            if (!string.Equals(licNueva, conductor.NumeroLicencia.Trim(), StringComparison.OrdinalIgnoreCase) &&
                await _conductorDataService.ExisteNumeroLicenciaCualquierEstadoAsync(licNueva, request.IdConductor, cancellationToken))
                throw new ConflictException($"Ya existe otro conductor con la licencia {licNueva}.");

            await _conductorDataService.ActualizarAsync(request.ToDataModel(), cancellationToken);

            var actualizado = await _conductorDataService.ObtenerPorIdAsync(request.IdConductor, cancellationToken)
                ?? throw new NotFoundException($"Conductor con ID {request.IdConductor} no encontrado.");
            return actualizado.ToResponse(advertencias);
        }

        public async Task<ConductorResponse?> ObtenerPorIdAsync(int idConductor, CancellationToken cancellationToken = default)
        {
            var result = await _conductorDataService.ObtenerPorIdAsync(idConductor, cancellationToken);
            return result?.ToResponse();
        }

        public async Task<IEnumerable<ConductorResponse>> ListarConductoresAsync(
            bool soloActivos = false,
            bool inactivosAlFinal = true,
            CancellationToken cancellationToken = default)
        {
            var results = await _conductorDataService.ListarAsync(soloActivos, inactivosAlFinal, cancellationToken);
            return results.Select(x => x.ToResponse());
        }

        public async Task<BusinessPagedResult<ConductorResponse>> BuscarConductoresAsync(ConductorFiltroRequest filtro, CancellationToken cancellationToken = default)
        {
            var pagedResult = await _conductorDataService.BuscarPaginadoAsync(filtro.ToDataModel(), cancellationToken);

            return new BusinessPagedResult<ConductorResponse>
            {
                Items = pagedResult.Items.Select(x => x.ToResponse()).ToList(),
                PageNumber = pagedResult.PageNumber,
                PageSize = pagedResult.PageSize,
                TotalRecords = pagedResult.TotalRecords
            };
        }

        public async Task<OperationResult> InactivarConductorAsync(int idConductor, CancellationToken cancellationToken = default)
        {
            var conductor = await _conductorDataService.ObtenerPorIdAsync(idConductor, cancellationToken);
            if (conductor == null) throw new NotFoundException($"Conductor con ID {idConductor} no encontrado.");

            if (string.Equals(conductor.EstadoConductor, CatalogoEstados.Inactivo, StringComparison.OrdinalIgnoreCase) || conductor.EsEliminado)
                return OperationResult.Fail("El conductor ya está inactivo.");

            await _conductorDataService.EliminarLogicoAsync(idConductor, cancellationToken);
            return OperationResult.Ok("Conductor inactivado correctamente.");
        }
    }
}
