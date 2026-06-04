using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Interfaces;
using MicroservicioAutosDataManagement.Mappers;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Services
{
    public class CategoriaVehiculoDataService : ICategoriaVehiculoDataService
    {
        private readonly IUnitOfWork _uow;

        public CategoriaVehiculoDataService(IUnitOfWork uow) => _uow = uow;

        public async Task<CategoriaVehiculoDataModel?> ObtenerPorIdAsync(int idCategoria, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.CategoriasVehiculos.ObtenerPorIdAsync(idCategoria);
            return entity is null ? null : CategoriaVehiculoDataMapper.ToDataModel(entity);
        }

        public async Task<List<CategoriaVehiculoDataModel>> ListarAsync(bool soloActivos = false, CancellationToken cancellationToken = default)
        {
            var entities = await _uow.CategoriasVehiculos.ListarAsync(soloActivos);
            return entities.Select(CategoriaVehiculoDataMapper.ToDataModel).ToList();
        }

        public Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdCategoria, CancellationToken cancellationToken = default) =>
            _uow.CategoriasVehiculos.ExisteNombreNormalizadoAsync(nombre, excludeIdCategoria);

        public Task<int> ContarVehiculosOperativosPorCategoriaAsync(int idCategoria, CancellationToken cancellationToken = default) =>
            _uow.CategoriasVehiculos.ContarVehiculosOperativosPorCategoriaAsync(idCategoria);

        public async Task<CategoriaVehiculoDataModel> CrearAsync(CategoriaVehiculoDataModel model, CancellationToken cancellationToken = default)
        {
            model.CategoriaGuid = model.CategoriaGuid == default ? Guid.NewGuid() : model.CategoriaGuid;
            var entity = CategoriaVehiculoDataMapper.ToEntity(model);
            entity.EstadoCategoria = CatalogoEstados.Activo;
            entity.EsEliminado = false;
            entity.FechaRegistroUtc = DateTime.UtcNow;
            entity.CreadoPorUsuario = string.IsNullOrWhiteSpace(model.CreadoPorUsuario) ? "SYSTEM" : model.CreadoPorUsuario.Trim();
            await _uow.CategoriasVehiculos.InsertarAsync(entity);
            await _uow.SaveChangesAsync(cancellationToken);
            return CategoriaVehiculoDataMapper.ToDataModel(entity);
        }

        public async Task ActualizarAsync(CategoriaVehiculoDataModel model, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.CategoriasVehiculos.ObtenerParaActualizarAsync(model.IdCategoria)
                ?? throw new KeyNotFoundException($"Categoría {model.IdCategoria} no encontrada.");

            entity.NombreCategoria = model.NombreCategoria;
            entity.DescripcionCategoria = model.DescripcionCategoria;
            entity.FechaModificacionUtc = DateTime.UtcNow;
            entity.ModificadoPorUsuario = string.IsNullOrWhiteSpace(model.ModificadoPorUsuario) ? "SYSTEM" : model.ModificadoPorUsuario.Trim();
            await _uow.SaveChangesAsync(cancellationToken);
        }

        public async Task InactivarAsync(int idCategoria, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.CategoriasVehiculos.ObtenerParaActualizarAsync(idCategoria)
                ?? throw new KeyNotFoundException($"Categoría {idCategoria} no encontrada.");

            entity.EstadoCategoria = CatalogoEstados.Inactivo;
            entity.EsEliminado = false;
            entity.FechaModificacionUtc = DateTime.UtcNow;
            entity.ModificadoPorUsuario = "SYSTEM";
            await _uow.SaveChangesAsync(cancellationToken);
        }
    }
}
