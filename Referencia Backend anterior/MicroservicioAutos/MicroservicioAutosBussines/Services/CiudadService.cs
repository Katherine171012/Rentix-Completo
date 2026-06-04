using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Ciudad;
using MicroservicioAutosBusiness.Exceptions;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosBusiness.Mappers;
using MicroservicioAutosBusiness.Validators;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Interfaces;

namespace MicroservicioAutosBusiness.Services
{
    public class CiudadService : ICiudadService
    {
        private readonly ICiudadDataService _ciudadDataService;
        private readonly IPaisDataService _paisDataService;

        public CiudadService(ICiudadDataService ciudadDataService, IPaisDataService paisDataService)
        {
            _ciudadDataService = ciudadDataService;
            _paisDataService = paisDataService;
        }

        public async Task<CiudadResponse> CrearCiudadAsync(CrearCiudadRequest request, CancellationToken cancellationToken = default)
        {
            var errors = CiudadValidator.ValidarCreacion(request);
            if (errors.Count > 0) throw new ValidationException("Error al crear ciudad", errors);

            var pais = await _paisDataService.ObtenerPorIdAsync(request.IdPais, cancellationToken);
            if (pais == null) throw new NotFoundException("El país no existe o fue eliminado.");
            if (!CatalogoEstados.EsActivo(pais.EstadoPais))
                throw new ConflictException("No se puede registrar una ciudad: el país está inactivo.");

            if (await _ciudadDataService.ExisteNombreEnPaisNormalizadoAsync(request.IdPais, request.NombreCiudad, null, cancellationToken))
                throw new ConflictException("Ya existe una ciudad con ese nombre en el mismo país.");

            var result = await _ciudadDataService.CrearAsync(request.ToDataModel(), cancellationToken);
            var response = result.ToResponse();
            response.NombrePais = pais.NombrePais;
            return response;
        }

        public async Task<OperationResult> ActualizarCiudadAsync(ActualizarCiudadRequest request, CancellationToken cancellationToken = default)
        {
            var errors = CiudadValidator.ValidarActualizacion(request);
            if (errors.Count > 0) throw new ValidationException("Error al actualizar ciudad", errors);

            var ciudad = await _ciudadDataService.ObtenerPorIdAsync(request.IdCiudad, cancellationToken);
            if (ciudad == null) throw new NotFoundException($"Ciudad con ID {request.IdCiudad} no encontrada.");

            var pais = await _paisDataService.ObtenerPorIdAsync(request.IdPais, cancellationToken);
            if (pais == null) throw new NotFoundException("El país no existe o fue eliminado.");
            if (!CatalogoEstados.EsActivo(pais.EstadoPais))
                throw new ConflictException("No se puede asignar un país inactivo.");

            if (await _ciudadDataService.ExisteNombreEnPaisNormalizadoAsync(request.IdPais, request.NombreCiudad, request.IdCiudad, cancellationToken))
                throw new ConflictException("Ya existe otra ciudad con ese nombre en el mismo país.");

            await _ciudadDataService.ActualizarAsync(request.ToDataModel(), cancellationToken);
            return OperationResult.Ok("Ciudad actualizada exitosamente.");
        }

        public async Task<CiudadResponse?> ObtenerPorIdAsync(int idCiudad, CancellationToken cancellationToken = default)
        {
            var result = await _ciudadDataService.ObtenerPorIdAsync(idCiudad, cancellationToken);
            return result?.ToResponse();
        }

        public async Task<IEnumerable<CiudadResponse>> ListarCiudadesAsync(bool soloActivos = false, CancellationToken cancellationToken = default)
        {
            var results = await _ciudadDataService.ListarAsync(soloActivos, cancellationToken);
            return results.Select(x => x.ToResponse());
        }

        public async Task<IEnumerable<CiudadResponse>> ListarCiudadesPorPaisAsync(int idPais, bool soloActivos = false, CancellationToken cancellationToken = default)
        {
            var results = await _ciudadDataService.ListarPorPaisAsync(idPais, soloActivos, cancellationToken);
            return results.Select(x => x.ToResponse());
        }

        public async Task<BusinessPagedResult<CiudadResponse>> BuscarCiudadesAsync(CiudadFiltroRequest filtro, CancellationToken cancellationToken = default)
        {
            var pagedResult = await _ciudadDataService.BuscarPaginadoAsync(filtro.ToDataModel(), cancellationToken);

            return new BusinessPagedResult<CiudadResponse>
            {
                Items = pagedResult.Items.Select(x => x.ToResponse()).ToList(),
                PageNumber = pagedResult.PageNumber,
                PageSize = pagedResult.PageSize,
                TotalRecords = pagedResult.TotalRecords
            };
        }

        public async Task<OperationResult> InactivarCiudadAsync(int idCiudad, bool forzar, CancellationToken cancellationToken = default)
        {
            var ciudad = await _ciudadDataService.ObtenerPorIdAsync(idCiudad, cancellationToken);
            if (ciudad == null) throw new NotFoundException($"Ciudad con ID {idCiudad} no encontrada.");

            if (!forzar)
            {
                var n = await _ciudadDataService.ContarLocalizacionesCatalogoActivasPorCiudadAsync(idCiudad, cancellationToken);
                if (n > 0)
                {
                    return OperationResult.Fail(
                        $"Existen {n} localización(es) activa(s) en esta ciudad. Use forzar=true para inactivar la ciudad.");
                }
            }

            await _ciudadDataService.InactivarAsync(idCiudad, cancellationToken);
            return OperationResult.Ok("Ciudad inactivada correctamente.");
        }
    }
}
