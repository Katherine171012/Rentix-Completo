using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Common;
using MicroservicioAutosDataManagement.Interfaces;
using MicroservicioAutosDataManagement.Mappers;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Services
{
    public class VehiculoDataService : IVehiculoDataService
    {
        private readonly IUnitOfWork _uow;

        public VehiculoDataService(IUnitOfWork uow) => _uow = uow;

        public async Task<VehiculoDataModel?> ObtenerPorIdAsync(int idVehiculo, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Vehiculos.ObtenerPorIdAsync(idVehiculo);
            return entity is null ? null : VehiculoDataMapper.ToDataModel(entity);
        }

        public async Task<VehiculoDataModel?> ObtenerPorPlacaAsync(string placa, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Vehiculos.ObtenerPorPlacaAsync(placa);
            return entity is null ? null : VehiculoDataMapper.ToDataModel(entity);
        }

        public async Task<VehiculoDataModel?> ObtenerPorCodigoAsync(string codigoInterno, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Vehiculos.ObtenerPorCodigoAsync(codigoInterno);
            return entity is null ? null : VehiculoDataMapper.ToDataModel(entity);
        }

        public Task<bool> ExistePlacaCualquierEstadoAsync(string placaVehiculo, int? excludeIdVehiculo, CancellationToken cancellationToken = default) =>
            _uow.Vehiculos.ExistePlacaCualquierEstadoAsync(placaVehiculo, excludeIdVehiculo);

        public Task<bool> ExisteCodigoInternoCualquierEstadoAsync(string codigoInterno, int? excludeIdVehiculo, CancellationToken cancellationToken = default) =>
            _uow.Vehiculos.ExisteCodigoInternoCualquierEstadoAsync(codigoInterno, excludeIdVehiculo);

        public async Task<List<VehiculoDataModel>> ListarAsync(bool soloActivos = false, bool inactivosAlFinal = false, CancellationToken cancellationToken = default)
        {
            var entities = await _uow.Vehiculos.ListarAsync();
            var query = entities.AsQueryable();

            if (soloActivos)
                query = query.Where(v => !VehiculoEstados.EsInactivo(v.EstadoVehiculo));

            query = inactivosAlFinal && !soloActivos
                ? query.OrderBy(v => VehiculoEstados.EsInactivo(v.EstadoVehiculo) ? 1 : 0).ThenBy(v => v.ModeloVehiculo)
                : query.OrderBy(v => v.ModeloVehiculo);

            return query.Select(VehiculoDataMapper.ToDataModel).ToList();
        }

        public async Task<DataPagedResult<VehiculoDataModel>> BuscarPaginadoAsync(VehiculoFiltroDataModel filtro, CancellationToken cancellationToken = default)
        {
            var todos = await _uow.Vehiculos.ListarAsync();
            var query = todos.AsQueryable();

            if (filtro.SoloActivos)
                query = query.Where(v => !VehiculoEstados.EsInactivo(v.EstadoVehiculo));

            if (!string.IsNullOrWhiteSpace(filtro.Parametro))
            {
                var p = filtro.Parametro.Trim();
                query = query.Where(v =>
                    v.ModeloVehiculo.Contains(p, StringComparison.OrdinalIgnoreCase) ||
                    v.PlacaVehiculo.Contains(p, StringComparison.OrdinalIgnoreCase) ||
                    v.CodigoInternoVehiculo.Contains(p, StringComparison.OrdinalIgnoreCase) ||
                    v.ColorVehiculo.Contains(p, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(filtro.PlacaVehiculo))
                query = query.Where(v => v.PlacaVehiculo.Contains(filtro.PlacaVehiculo, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(filtro.CodigoInternoVehiculo))
                query = query.Where(v => v.CodigoInternoVehiculo.Contains(filtro.CodigoInternoVehiculo, StringComparison.OrdinalIgnoreCase));

            if (filtro.IdMarca.HasValue)
                query = query.Where(v => v.IdMarca == filtro.IdMarca.Value);

            if (filtro.IdCategoria.HasValue)
                query = query.Where(v => v.IdCategoria == filtro.IdCategoria.Value);

            if (filtro.LocalizacionActual.HasValue)
                query = query.Where(v => v.LocalizacionActual == filtro.LocalizacionActual.Value);

            if (!string.IsNullOrWhiteSpace(filtro.EstadoVehiculo))
            {
                var estadoFiltro = VehiculoEstados.Normalizar(filtro.EstadoVehiculo);
                if (!VehiculoEstados.EsEstadoValido(estadoFiltro))
                    throw new InvalidOperationException($"Estado de vehículo inválido: {filtro.EstadoVehiculo}. Use ACT o INA.");
                query = query.Where(v => string.Equals(v.EstadoVehiculo, estadoFiltro, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(filtro.TipoCombustible))
                query = query.Where(v => v.TipoCombustible == filtro.TipoCombustible);

            if (!string.IsNullOrWhiteSpace(filtro.TipoTransmision))
                query = query.Where(v => v.TipoTransmision == filtro.TipoTransmision);

            if (filtro.InactivosAlFinal && !filtro.SoloActivos)
                query = query.OrderBy(v => VehiculoEstados.EsInactivo(v.EstadoVehiculo) ? 1 : 0).ThenBy(v => v.ModeloVehiculo);
            else
                query = query.OrderBy(v => v.ModeloVehiculo);

            var total = query.Count();
            var items = query
                .Skip((filtro.PageNumber - 1) * filtro.PageSize)
                .Take(filtro.PageSize)
                .Select(VehiculoDataMapper.ToDataModel)
                .ToList();

            return new DataPagedResult<VehiculoDataModel>
            {
                Items = items,
                PageNumber = filtro.PageNumber,
                PageSize = filtro.PageSize,
                TotalRecords = total
            };
        }

        public async Task<List<VehiculoDataModel>> BuscarDisponiblesAsync(int localizacionOrigen, DateTime fechaInicio, DateTime fechaFin, int? idCategoria = null, CancellationToken cancellationToken = default)
        {
            var vehiculos = await _uow.Vehiculos.ListarAsync();
            var query = vehiculos
                .Where(v => !v.EsEliminado)
                .Where(v => v.LocalizacionActual == localizacionOrigen)
                .Where(v => VehiculoEstados.EsEstadoDisponibleParaBusqueda(v.EstadoVehiculo))
                .Where(v =>
                    v.Marca.EstadoMarca == CatalogoEstados.Activo && !v.Marca.EsEliminado &&
                    v.Categoria.EstadoCategoria == CatalogoEstados.Activo && !v.Categoria.EsEliminado);

            if (idCategoria.HasValue)
                query = query.Where(v => v.IdCategoria == idCategoria.Value);

            var disponibles = new List<VehiculoDataModel>();

            foreach (var vehiculo in query)
            {
                if (await VerificarDisponibilidadAsync(vehiculo.IdVehiculo, fechaInicio, fechaFin, null, cancellationToken))
                    disponibles.Add(VehiculoDataMapper.ToDataModel(vehiculo));
            }

            return disponibles;
        }

        public async Task<bool> VerificarDisponibilidadAsync(int idVehiculo, DateTime fechaInicio, DateTime fechaFin, int? excluirIdReserva = null, CancellationToken cancellationToken = default)
        {
            var reservas = await _uow.Reservas.ListarPorVehiculoAsync(idVehiculo);

            return !reservas.Any(r =>
                (!excluirIdReserva.HasValue || r.IdReserva != excluirIdReserva.Value) &&
                !r.ResEsEliminado &&
                ReservaEstados.BloqueaDisponibilidadVehiculo(r.ResEstado) &&
                fechaInicio < r.ResFechaFin &&
                fechaFin > r.ResFechaInicio);
        }

        public async Task<VehiculoDataModel> CrearAsync(VehiculoDataModel model, CancellationToken cancellationToken = default)
        {
            model.VehiculoGuid = model.VehiculoGuid == default ? Guid.NewGuid() : model.VehiculoGuid;
            model.PlacaVehiculo = model.PlacaVehiculo.Trim().ToUpperInvariant();
            model.ImagenVehiculo = NormalizarImagenVehiculo(model.ImagenVehiculo);

            var codigoSolicitado = model.CodigoInternoVehiculo?.Trim();
            if (string.IsNullOrEmpty(codigoSolicitado))
                model.CodigoInternoVehiculo = await GenerarCodigoInternoUnicoAsync(cancellationToken);
            else
                model.CodigoInternoVehiculo = codigoSolicitado.ToUpperInvariant();

            model.EstadoVehiculo = VehiculoEstados.Activo;
            model.EsEliminado = false;
            model.FechaRegistroUtc = DateTime.UtcNow;
            if (string.IsNullOrWhiteSpace(model.OrigenRegistro))
                model.OrigenRegistro = "API";

            var entity = VehiculoDataMapper.ToEntity(model);
            await _uow.Vehiculos.InsertarAsync(entity);
            await _uow.SaveChangesAsync(cancellationToken);
            return VehiculoDataMapper.ToDataModel(entity);
        }

        public async Task ActualizarAsync(VehiculoDataModel model, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Vehiculos.ObtenerParaActualizarAsync(model.IdVehiculo)
                ?? throw new KeyNotFoundException($"Vehiculo {model.IdVehiculo} no encontrado.");

            entity.PlacaVehiculo = model.PlacaVehiculo.Trim().ToUpperInvariant();
            entity.ImagenVehiculo = NormalizarImagenVehiculo(model.ImagenVehiculo);
            entity.IdMarca = model.IdMarca;
            entity.IdCategoria = model.IdCategoria;
            entity.LocalizacionActual = model.LocalizacionActual;
            entity.ModeloVehiculo = model.ModeloVehiculo;
            entity.AñoFabricacion = model.AñoFabricacion;
            entity.ColorVehiculo = model.ColorVehiculo;
            entity.TipoCombustible = model.TipoCombustible;
            entity.TipoTransmision = model.TipoTransmision;
            entity.CapacidadPasajeros = model.CapacidadPasajeros;
            entity.CapacidadMaletas = model.CapacidadMaletas;
            entity.NumeroPuertas = model.NumeroPuertas;
            entity.PrecioBaseDia = model.PrecioBaseDia;
            entity.KilometrajeActual = model.KilometrajeActual;

            var estadoNormalizado = VehiculoEstados.Normalizar(model.EstadoVehiculo);
            if (!VehiculoEstados.EsEstadoValido(estadoNormalizado))
                throw new InvalidOperationException($"Estado de vehículo inválido: {model.EstadoVehiculo}. Use ACT o INA.");
            entity.EstadoVehiculo = estadoNormalizado;

            await _uow.SaveChangesAsync(cancellationToken);
        }

        public async Task EliminarLogicoAsync(int idVehiculo, CancellationToken cancellationToken = default)
        {
            await _uow.Vehiculos.EliminarAsync(idVehiculo);
            await _uow.SaveChangesAsync(cancellationToken);
        }

        public async Task ReactivarAsync(int idVehiculo, CancellationToken cancellationToken = default)
        {
            await _uow.Vehiculos.ReactivarAsync(idVehiculo);
            await _uow.SaveChangesAsync(cancellationToken);
        }

        public async Task CambiarEstadoAsync(int idVehiculo, string estado, CancellationToken cancellationToken = default)
        {
            var estadoNormalizado = VehiculoEstados.Normalizar(estado);
            if (!VehiculoEstados.EsEstadoValido(estadoNormalizado))
                throw new InvalidOperationException($"Estado de vehículo inválido: {estado}. Use ACT o INA.");

            await _uow.Vehiculos.CambiarEstadoAsync(idVehiculo, estadoNormalizado);
            await _uow.SaveChangesAsync(cancellationToken);
        }

        private async Task<string> GenerarCodigoInternoUnicoAsync(CancellationToken cancellationToken)
        {
            for (var i = 0; i < 25; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var codigo = "V" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();
                if (!await _uow.Vehiculos.ExisteCodigoInternoCualquierEstadoAsync(codigo, null))
                    return codigo;
            }

            throw new InvalidOperationException("No se pudo generar un código interno único para el vehículo.");
        }

        private static string? NormalizarImagenVehiculo(string? imagenVehiculo)
        {
            if (string.IsNullOrWhiteSpace(imagenVehiculo))
                return null;

            return imagenVehiculo.Trim();
        }
    }
}
