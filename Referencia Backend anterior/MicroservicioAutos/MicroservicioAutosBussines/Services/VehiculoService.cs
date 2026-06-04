using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Vehiculo;
using MicroservicioAutosBusiness.Exceptions;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosBusiness.Mappers;
using MicroservicioAutosBusiness.Validators;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Interfaces;

namespace MicroservicioAutosBusiness.Services
{
    public class VehiculoService : IVehiculoService
    {
        private readonly IVehiculoDataService _vehiculoDataService;
        private readonly IMarcaVehiculoDataService _marcaVehiculoDataService;
        private readonly ICategoriaVehiculoDataService _categoriaVehiculoDataService;
        private readonly ILocalizacionDataService _localizacionDataService;
        private readonly IReservaDataService _reservaDataService;

        public VehiculoService(
            IVehiculoDataService vehiculoDataService,
            IMarcaVehiculoDataService marcaVehiculoDataService,
            ICategoriaVehiculoDataService categoriaVehiculoDataService,
            ILocalizacionDataService localizacionDataService,
            IReservaDataService reservaDataService)
        {
            _vehiculoDataService = vehiculoDataService;
            _marcaVehiculoDataService = marcaVehiculoDataService;
            _categoriaVehiculoDataService = categoriaVehiculoDataService;
            _localizacionDataService = localizacionDataService;
            _reservaDataService = reservaDataService;
        }

        public async Task<VehiculoResponse> CrearVehiculoAsync(CrearVehiculoRequest request, CancellationToken cancellationToken = default)
        {
            var errors = VehiculoValidator.ValidarCreacion(request);
            if (errors.Count > 0) throw new ValidationException("Error al crear vehículo", errors);

            var placaNorm = request.PlacaVehiculo.Trim().ToUpperInvariant();
            if (await _vehiculoDataService.ExistePlacaCualquierEstadoAsync(placaNorm, null, cancellationToken))
                throw new ConflictException("Ya existe un vehículo con esa placa.");

            if (!string.IsNullOrWhiteSpace(request.CodigoInternoVehiculo))
            {
                var cod = request.CodigoInternoVehiculo.Trim().ToUpperInvariant();
                if (await _vehiculoDataService.ExisteCodigoInternoCualquierEstadoAsync(cod, null, cancellationToken))
                    throw new ConflictException("Ya existe un vehículo con ese código interno.");
            }

            await AsegurarMarcaCategoriaLocalizacionActivasAsync(
                request.IdMarca, request.IdCategoria, request.LocalizacionActual, cancellationToken);

            var model = request.ToDataModel();
            if (string.IsNullOrWhiteSpace(model.OrigenRegistro))
                model.OrigenRegistro = "API";

            var result = await _vehiculoDataService.CrearAsync(model, cancellationToken);
            return result.ToResponse();
        }

        public async Task<OperationResult> ActualizarVehiculoAsync(
            ActualizarVehiculoRequest request,
            bool forzarCambioLocalizacion = false,
            CancellationToken cancellationToken = default)
        {
            request.EstadoVehiculo = VehiculoEstados.Normalizar(request.EstadoVehiculo);

            var errors = VehiculoValidator.ValidarActualizacion(request);
            if (errors.Count > 0) throw new ValidationException("Error al actualizar vehículo", errors);

            var vehiculo = await _vehiculoDataService.ObtenerPorIdAsync(request.IdVehiculo, cancellationToken);
            if (vehiculo == null) throw new NotFoundException($"Vehículo con ID {request.IdVehiculo} no encontrado.");

            var placaRequest = request.PlacaVehiculo.Trim().ToUpperInvariant();
            var placaActual = vehiculo.PlacaVehiculo.Trim().ToUpperInvariant();
            if (!string.Equals(placaRequest, placaActual, StringComparison.Ordinal) &&
                await _vehiculoDataService.ExistePlacaCualquierEstadoAsync(placaRequest, request.IdVehiculo, cancellationToken))
            {
                throw new ConflictException("Ya existe un vehículo con esa placa.");
            }

            if (request.KilometrajeActual < vehiculo.KilometrajeActual)
                throw new ValidationException("El kilometraje solo puede mantenerse o aumentar.", new[] { "El kilometraje indicado es menor al registrado." });

            await AsegurarMarcaCategoriaLocalizacionActivasAsync(
                request.IdMarca, request.IdCategoria, request.LocalizacionActual, cancellationToken);

            if (request.LocalizacionActual != vehiculo.LocalizacionActual)
            {
                var hayReserva = await _reservaDataService.ExisteReservaQueBloqueaCalendarioVigenteOFuturaPorVehiculoAsync(
                    request.IdVehiculo, DateTime.UtcNow, cancellationToken);

                if (hayReserva && !forzarCambioLocalizacion)
                {
                    return OperationResult.Fail(
                        "El vehículo tiene reserva(s) pendiente(s) o confirmada(s) vigentes o futuras. " +
                        "Use forzarCambioLocalizacion=true en la petición para cambiar de sede.");
                }
            }

            await _vehiculoDataService.ActualizarAsync(request.ToDataModel(), cancellationToken);
            return OperationResult.Ok("Vehiculo actualizado exitosamente.");
        }

        public async Task<VehiculoResponse?> ObtenerPorIdAsync(int idVehiculo, CancellationToken cancellationToken = default)
        {
            var result = await _vehiculoDataService.ObtenerPorIdAsync(idVehiculo, cancellationToken);
            if (result == null) throw new NotFoundException($"Vehículo con ID {idVehiculo} no encontrado.");
            return result.ToResponse();
        }

        public async Task<IEnumerable<VehiculoResponse>> ListarVehiculosAsync(
            bool soloActivos = false,
            bool inactivosAlFinal = true,
            CancellationToken cancellationToken = default)
        {
            var results = await _vehiculoDataService.ListarAsync(soloActivos, inactivosAlFinal, cancellationToken);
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

            var pagedResult = await _vehiculoDataService.BuscarPaginadoAsync(filtro.ToDataModel(), cancellationToken);

            return new BusinessPagedResult<VehiculoResponse>
            {
                Items = pagedResult.Items.Select(x => x.ToResponse()).ToList(),
                PageNumber = pagedResult.PageNumber,
                PageSize = pagedResult.PageSize,
                TotalRecords = pagedResult.TotalRecords
            };
        }

        public async Task<IEnumerable<VehiculoResponse>> BuscarVehiculosDisponiblesAsync(BuscarVehiculoDisponibleRequest request, CancellationToken cancellationToken = default)
        {
            var results = await _vehiculoDataService.BuscarDisponiblesAsync(request.LocalizacionOrigen, request.FechaInicio, request.FechaFin, request.IdCategoria, cancellationToken);
            return results.Select(x => x.ToResponse());
        }

        public async Task<bool> VerificarDisponibilidadAsync(VerificarDisponibilidadVehiculoRequest request, CancellationToken cancellationToken = default)
        {
            return await _vehiculoDataService.VerificarDisponibilidadAsync(request.IdVehiculo, request.FechaInicio, request.FechaFin, null, cancellationToken);
        }

        public async Task<OperationResult> InactivarVehiculoAsync(int idVehiculo, CancellationToken cancellationToken = default)
        {
            var vehiculo = await _vehiculoDataService.ObtenerPorIdAsync(idVehiculo, cancellationToken);
            if (vehiculo == null) throw new NotFoundException($"Vehículo con ID {idVehiculo} no encontrado.");

            if (VehiculoEstados.EsInactivo(vehiculo.EstadoVehiculo))
                return OperationResult.Fail("El vehículo ya está inactivo.");

            var desdeUtc = DateTime.UtcNow;
            if (await _reservaDataService.ExisteReservaConfirmadaVigenteOFuturaPorVehiculoAsync(idVehiculo, desdeUtc, cancellationToken))
            {
                return OperationResult.Fail(
                    "No se puede inactivar: existen reservas confirmadas (CON) con vigencia actual o futura.");
            }

            await _vehiculoDataService.EliminarLogicoAsync(idVehiculo, cancellationToken);
            return OperationResult.Ok("Vehículo inactivado correctamente.");
        }

        public async Task<OperationResult> ActivarVehiculoAsync(int idVehiculo, CancellationToken cancellationToken = default)
        {
            var vehiculo = await _vehiculoDataService.ObtenerPorIdAsync(idVehiculo, cancellationToken);
            if (vehiculo == null) throw new NotFoundException($"Vehículo con ID {idVehiculo} no encontrado.");

            if (!VehiculoEstados.EsInactivo(vehiculo.EstadoVehiculo) && !vehiculo.EsEliminado)
                return OperationResult.Fail("El vehículo ya está activo.");

            await _vehiculoDataService.ReactivarAsync(idVehiculo, cancellationToken);
            return OperationResult.Ok("Vehículo activado correctamente.");
        }

        public async Task<OperationResult> MarcarMantenimientoAsync(int idVehiculo, CancellationToken cancellationToken = default)
        {
            var vehiculo = await _vehiculoDataService.ObtenerPorIdAsync(idVehiculo, cancellationToken);
            if (vehiculo == null) throw new NotFoundException($"Vehículo con ID {idVehiculo} no encontrado.");

            if (VehiculoEstados.EsInactivo(vehiculo.EstadoVehiculo))
                return OperationResult.Fail("No se puede poner en mantenimiento un vehículo inactivo.");
            return OperationResult.Fail("El estado MAN ya no es válido. Use únicamente ACT o INA.");
        }

        public async Task<OperationResult> MarcarDisponibleAsync(int idVehiculo, CancellationToken cancellationToken = default)
        {
            var vehiculo = await _vehiculoDataService.ObtenerPorIdAsync(idVehiculo, cancellationToken);
            if (vehiculo == null) throw new NotFoundException($"Vehículo con ID {idVehiculo} no encontrado.");

            if (VehiculoEstados.EsInactivo(vehiculo.EstadoVehiculo))
                return OperationResult.Fail("No se puede poner en disponible un vehículo inactivo sin activarlo primero.");

            if (VehiculoEstados.EsEstadoDisponibleParaBusqueda(vehiculo.EstadoVehiculo))
                return OperationResult.Fail("El vehículo ya está disponible.");

            await _vehiculoDataService.CambiarEstadoAsync(idVehiculo, VehiculoEstados.Activo, cancellationToken);
            return OperationResult.Ok("Vehículo marcado como disponible.");
        }

        private async Task AsegurarMarcaCategoriaLocalizacionActivasAsync(
            int idMarca,
            int idCategoria,
            int idLocalizacion,
            CancellationToken cancellationToken)
        {
            var marca = await _marcaVehiculoDataService.ObtenerPorIdAsync(idMarca, cancellationToken);
            if (marca == null || marca.EsEliminado || !CatalogoEstados.EsActivo(marca.EstadoMarca))
                throw new ConflictException("La marca no existe, está inactiva o fue eliminada.");

            var categoria = await _categoriaVehiculoDataService.ObtenerPorIdAsync(idCategoria, cancellationToken);
            if (categoria == null || categoria.EsEliminado || !CatalogoEstados.EsActivo(categoria.EstadoCategoria))
                throw new ConflictException("La categoría no existe, está inactiva o fue eliminada.");

            var loc = await _localizacionDataService.ObtenerPorIdAsync(idLocalizacion, cancellationToken);
            if (loc == null || loc.EsEliminado || !CatalogoEstados.EsActivo(loc.EstadoLocalizacion))
                throw new ConflictException("La localización no existe, está inactiva o fue eliminada.");
        }
    }
}
