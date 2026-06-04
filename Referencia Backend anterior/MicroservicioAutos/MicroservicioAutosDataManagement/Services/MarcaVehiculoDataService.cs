using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Interfaces;
using MicroservicioAutosDataManagement.Mappers;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Services
{
    public class MarcaVehiculoDataService : IMarcaVehiculoDataService
    {
        private readonly IUnitOfWork _uow;

        public MarcaVehiculoDataService(IUnitOfWork uow) => _uow = uow;

        public async Task<MarcaVehiculoDataModel?> ObtenerPorIdAsync(int idMarca, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.MarcasVehiculos.ObtenerPorIdAsync(idMarca);
            return entity is null ? null : MarcaVehiculoDataMapper.ToDataModel(entity);
        }

        public async Task<List<MarcaVehiculoDataModel>> ListarAsync(bool soloActivos = false, CancellationToken cancellationToken = default)
        {
            var entities = await _uow.MarcasVehiculos.ListarAsync(soloActivos);
            return entities.Select(MarcaVehiculoDataMapper.ToDataModel).ToList();
        }

        public Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdMarca, CancellationToken cancellationToken = default) =>
            _uow.MarcasVehiculos.ExisteNombreNormalizadoAsync(nombre, excludeIdMarca);

        public Task<int> ContarVehiculosOperativosPorMarcaAsync(int idMarca, CancellationToken cancellationToken = default) =>
            _uow.MarcasVehiculos.ContarVehiculosOperativosPorMarcaAsync(idMarca);

        public async Task<MarcaVehiculoDataModel> CrearAsync(MarcaVehiculoDataModel model, CancellationToken cancellationToken = default)
        {
            model.MarcaGuid = model.MarcaGuid == default ? Guid.NewGuid() : model.MarcaGuid;
            var entity = MarcaVehiculoDataMapper.ToEntity(model);
            entity.EstadoMarca = CatalogoEstados.Activo;
            entity.EsEliminado = false;
            entity.FechaRegistroUtc = DateTime.UtcNow;
            entity.CreadoPorUsuario = string.IsNullOrWhiteSpace(model.CreadoPorUsuario) ? "SYSTEM" : model.CreadoPorUsuario.Trim();
            await _uow.MarcasVehiculos.InsertarAsync(entity);
            await _uow.SaveChangesAsync(cancellationToken);
            return MarcaVehiculoDataMapper.ToDataModel(entity);
        }

        public async Task ActualizarAsync(MarcaVehiculoDataModel model, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.MarcasVehiculos.ObtenerParaActualizarAsync(model.IdMarca)
                ?? throw new KeyNotFoundException($"Marca {model.IdMarca} no encontrada.");

            entity.NombreMarca = model.NombreMarca;
            entity.FechaModificacionUtc = DateTime.UtcNow;
            entity.ModificadoPorUsuario = string.IsNullOrWhiteSpace(model.ModificadoPorUsuario) ? "SYSTEM" : model.ModificadoPorUsuario.Trim();
            await _uow.SaveChangesAsync(cancellationToken);
        }

        public async Task InactivarAsync(int idMarca, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.MarcasVehiculos.ObtenerParaActualizarAsync(idMarca)
                ?? throw new KeyNotFoundException($"Marca {idMarca} no encontrada.");

            entity.EstadoMarca = CatalogoEstados.Inactivo;
            entity.EsEliminado = false;
            entity.FechaModificacionUtc = DateTime.UtcNow;
            entity.ModificadoPorUsuario = "SYSTEM";
            await _uow.SaveChangesAsync(cancellationToken);
        }
    }
}
