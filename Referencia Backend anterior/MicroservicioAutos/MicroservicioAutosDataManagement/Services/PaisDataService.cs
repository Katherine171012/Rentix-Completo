using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Interfaces;
using MicroservicioAutosDataManagement.Mappers;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Services
{
    public class PaisDataService : IPaisDataService
    {
        private readonly IUnitOfWork _uow;

        public PaisDataService(IUnitOfWork uow) => _uow = uow;

        public async Task<PaisDataModel?> ObtenerPorIdAsync(int idPais, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Paises.ObtenerPorIdAsync(idPais);
            return entity is null ? null : PaisDataMapper.ToDataModel(entity);
        }

        public async Task<List<PaisDataModel>> ListarAsync(bool soloActivos = false, CancellationToken cancellationToken = default)
        {
            var entities = await _uow.Paises.ListarAsync(soloActivos);
            return entities.Select(PaisDataMapper.ToDataModel).ToList();
        }

        public Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdPais, CancellationToken cancellationToken = default) =>
            _uow.Paises.ExisteNombreNormalizadoAsync(nombre, excludeIdPais);

        public Task<int> ContarCiudadesCatalogoActivasPorPaisAsync(int idPais, CancellationToken cancellationToken = default) =>
            _uow.Paises.ContarCiudadesCatalogoActivasPorPaisAsync(idPais);

        public async Task<PaisDataModel> CrearAsync(PaisDataModel model, CancellationToken cancellationToken = default)
        {
            model.PaisGuid = model.PaisGuid == default ? Guid.NewGuid() : model.PaisGuid;
            var entity = PaisDataMapper.ToEntity(model);
            entity.EstadoPais = CatalogoEstados.Activo;
            entity.EsEliminado = false;
            entity.FechaRegistroUtc = DateTime.UtcNow;
            entity.CreadoPorUsuario = string.IsNullOrWhiteSpace(model.CreadoPorUsuario) ? "SYSTEM" : model.CreadoPorUsuario.Trim();
            await _uow.Paises.InsertarAsync(entity);
            await _uow.SaveChangesAsync(cancellationToken);
            return PaisDataMapper.ToDataModel(entity);
        }

        public async Task ActualizarAsync(PaisDataModel model, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Paises.ObtenerParaActualizarAsync(model.IdPais)
                ?? throw new KeyNotFoundException($"País {model.IdPais} no encontrado.");

            entity.NombrePais = model.NombrePais;
            entity.FechaModificacionUtc = DateTime.UtcNow;
            entity.ModificadoPorUsuario = string.IsNullOrWhiteSpace(model.ModificadoPorUsuario) ? "SYSTEM" : model.ModificadoPorUsuario.Trim();
            await _uow.SaveChangesAsync(cancellationToken);
        }

        public async Task InactivarAsync(int idPais, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Paises.ObtenerParaActualizarAsync(idPais)
                ?? throw new KeyNotFoundException($"País {idPais} no encontrado.");

            entity.EstadoPais = CatalogoEstados.Inactivo;
            entity.EsEliminado = false;
            entity.FechaModificacionUtc = DateTime.UtcNow;
            entity.ModificadoPorUsuario = "SYSTEM";
            await _uow.SaveChangesAsync(cancellationToken);
        }
    }
}
