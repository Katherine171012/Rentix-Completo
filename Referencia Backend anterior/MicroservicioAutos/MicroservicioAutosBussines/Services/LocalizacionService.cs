using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Localizacion;
using MicroservicioAutosBusiness.Exceptions;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosBusiness.Mappers;
using MicroservicioAutosBusiness.Validators;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Interfaces;

namespace MicroservicioAutosBusiness.Services
{
    public class LocalizacionService : ILocalizacionService
    {
        private readonly ILocalizacionDataService _localizacionDataService;
        private readonly ICiudadDataService _ciudadDataService;
        private readonly IPaisDataService _paisDataService;

        public LocalizacionService(
            ILocalizacionDataService localizacionDataService,
            ICiudadDataService ciudadDataService,
            IPaisDataService paisDataService)
        {
            _localizacionDataService = localizacionDataService;
            _ciudadDataService = ciudadDataService;
            _paisDataService = paisDataService;
        }

        public async Task<LocalizacionResponse> CrearLocalizacionAsync(CrearLocalizacionRequest request, CancellationToken cancellationToken = default)
        {
            var errors = LocalizacionValidator.ValidarCreacion(request);
            if (errors.Count > 0) throw new ValidationException("Error al crear localización", errors);

            await AsegurarCiudadYPaisActivosAsync(request.IdCiudad, cancellationToken);

            var model = request.ToDataModel();
            if (string.IsNullOrWhiteSpace(model.OrigenRegistro))
                model.OrigenRegistro = "API";

            var result = await _localizacionDataService.CrearAsync(model, cancellationToken);
            return result.ToResponse();
        }

        public async Task<OperationResult> ActualizarLocalizacionAsync(ActualizarLocalizacionRequest request, CancellationToken cancellationToken = default)
        {
            var errors = LocalizacionValidator.ValidarActualizacion(request);
            if (errors.Count > 0) throw new ValidationException("Error al actualizar localización", errors);

            var localizacion = await _localizacionDataService.ObtenerPorIdAsync(request.IdLocalizacion, cancellationToken);
            if (localizacion == null) throw new NotFoundException($"Localización con ID {request.IdLocalizacion} no encontrada.");

            await AsegurarCiudadYPaisActivosAsync(request.IdCiudad, cancellationToken);

            await _localizacionDataService.ActualizarAsync(request.ToDataModel(), cancellationToken);
            return OperationResult.Ok("Localización actualizada exitosamente.");
        }

        public async Task<LocalizacionResponse?> ObtenerPorIdAsync(int idLocalizacion, CancellationToken cancellationToken = default)
        {
            var result = await _localizacionDataService.ObtenerPorIdAsync(idLocalizacion, cancellationToken);
            return result?.ToResponse();
        }

        public async Task<IEnumerable<LocalizacionResponse>> ListarLocalizacionesAsync(bool soloActivos = false, CancellationToken cancellationToken = default)
        {
            var results = await _localizacionDataService.ListarAsync(soloActivos, cancellationToken);
            return results.Select(x => x.ToResponse());
        }

        public async Task<BusinessPagedResult<LocalizacionResponse>> BuscarLocalizacionesAsync(LocalizacionFiltroRequest filtro, CancellationToken cancellationToken = default)
        {
            var pagedResult = await _localizacionDataService.BuscarPaginadoAsync(filtro.ToDataModel(), cancellationToken);

            return new BusinessPagedResult<LocalizacionResponse>
            {
                Items = pagedResult.Items.Select(x => x.ToResponse()).ToList(),
                PageNumber = pagedResult.PageNumber,
                PageSize = pagedResult.PageSize,
                TotalRecords = pagedResult.TotalRecords
            };
        }

        public async Task<OperationResult> InactivarLocalizacionAsync(int idLocalizacion, bool forzar, CancellationToken cancellationToken = default)
        {
            var localizacion = await _localizacionDataService.ObtenerPorIdAsync(idLocalizacion, cancellationToken);
            if (localizacion == null) throw new NotFoundException($"Localización con ID {idLocalizacion} no encontrada.");

            if (!forzar)
            {
                var n = await _localizacionDataService.ContarVehiculosOperativosPorLocalizacionAsync(idLocalizacion, cancellationToken);
                if (n > 0)
                {
                    return OperationResult.Fail(
                        $"Existen {n} vehículo(s) operativo(s) en esta localización. Use forzar=true para inactivarla.");
                }
            }

            try
            {
                await _localizacionDataService.EliminarLogicoAsync(idLocalizacion, cancellationToken);
            }
            catch (InvalidOperationException ex)
            {
                return OperationResult.Fail($"No se pudo inactivar la localización de forma segura: {ex.Message}");
            }

            return OperationResult.Ok("Localización inactivada correctamente.");
        }

        private async Task AsegurarCiudadYPaisActivosAsync(int idCiudad, CancellationToken cancellationToken)
        {
            var ciudad = await _ciudadDataService.ObtenerPorIdAsync(idCiudad, cancellationToken);
            if (ciudad == null || ciudad.EsEliminado)
                throw new NotFoundException("La ciudad no existe o fue eliminada.");

            if (!CatalogoEstados.EsActivo(ciudad.EstadoCiudad))
                throw new ConflictException("La ciudad está inactiva; no se puede usar en una localización.");

            var pais = await _paisDataService.ObtenerPorIdAsync(ciudad.IdPais, cancellationToken);
            if (pais == null || pais.EsEliminado)
                throw new NotFoundException("El país de la ciudad no existe o fue eliminado.");

            if (!CatalogoEstados.EsActivo(pais.EstadoPais))
                throw new ConflictException("El país está inactivo; no se puede registrar la localización en esta ciudad.");
        }
    }
}
