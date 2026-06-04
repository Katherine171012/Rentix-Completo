using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Common;
using MicroservicioAutosDataManagement.Interfaces;
using MicroservicioAutosDataManagement.Mappers;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Services
{
    public class CiudadDataService : ICiudadDataService
    {
        private readonly IUnitOfWork _uow;

        public CiudadDataService(IUnitOfWork uow) => _uow = uow;

        public async Task<CiudadDataModel?> ObtenerPorIdAsync(int idCiudad, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Ciudades.ObtenerPorIdAsync(idCiudad);
            return entity is null ? null : CiudadDataMapper.ToDataModel(entity);
        }

        public async Task<List<CiudadDataModel>> ListarAsync(bool soloActivos = false, CancellationToken cancellationToken = default)
        {
            var entities = await _uow.Ciudades.ListarAsync(soloActivos);
            return entities.Select(CiudadDataMapper.ToDataModel).ToList();
        }

        public async Task<List<CiudadDataModel>> ListarPorPaisAsync(int idPais, bool soloActivos = false, CancellationToken cancellationToken = default)
        {
            var entities = await _uow.Ciudades.ListarPorPaisAsync(idPais, soloActivos);
            return entities.Select(CiudadDataMapper.ToDataModel).ToList();
        }

        public async Task<DataPagedResult<CiudadDataModel>> BuscarPaginadoAsync(CiudadFiltroDataModel filtro, CancellationToken cancellationToken = default)
        {
            var todos = await _uow.Ciudades.ListarAsync(soloActivos: false);
            var query = todos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filtro.NombreCiudad))
                query = query.Where(c => c.NombreCiudad.Contains(filtro.NombreCiudad, StringComparison.OrdinalIgnoreCase));

            if (filtro.IdPais.HasValue)
                query = query.Where(c => c.IdPais == filtro.IdPais.Value);

            var total = query.Count();
            var items = query
                .Skip((filtro.PageNumber - 1) * filtro.PageSize)
                .Take(filtro.PageSize)
                .Select(CiudadDataMapper.ToDataModel)
                .ToList();

            return new DataPagedResult<CiudadDataModel>
            {
                Items = items,
                PageNumber = filtro.PageNumber,
                PageSize = filtro.PageSize,
                TotalRecords = total
            };
        }

        public Task<bool> ExisteNombreEnPaisNormalizadoAsync(int idPais, string nombreCiudad, int? excludeIdCiudad, CancellationToken cancellationToken = default) =>
            _uow.Ciudades.ExisteNombreEnPaisNormalizadoAsync(idPais, nombreCiudad, excludeIdCiudad);

        public Task<int> ContarLocalizacionesCatalogoActivasPorCiudadAsync(int idCiudad, CancellationToken cancellationToken = default) =>
            _uow.Ciudades.ContarLocalizacionesCatalogoActivasPorCiudadAsync(idCiudad);

        public async Task<CiudadDataModel> CrearAsync(CiudadDataModel model, CancellationToken cancellationToken = default)
        {
            model.CiudadGuid = model.CiudadGuid == default ? Guid.NewGuid() : model.CiudadGuid;
            var entity = CiudadDataMapper.ToEntity(model);
            entity.EstadoCiudad = CatalogoEstados.Activo;
            entity.EsEliminado = false;
            entity.FechaRegistroUtc = DateTime.UtcNow;
            entity.CreadoPorUsuario = string.IsNullOrWhiteSpace(model.CreadoPorUsuario) ? "SYSTEM" : model.CreadoPorUsuario.Trim();
            await _uow.Ciudades.InsertarAsync(entity);
            await _uow.SaveChangesAsync(cancellationToken);
            return CiudadDataMapper.ToDataModel(entity);
        }

        public async Task ActualizarAsync(CiudadDataModel model, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Ciudades.ObtenerParaActualizarAsync(model.IdCiudad)
                ?? throw new KeyNotFoundException($"Ciudad {model.IdCiudad} no encontrada.");

            entity.NombreCiudad = model.NombreCiudad;
            entity.IdPais = model.IdPais;
            entity.FechaModificacionUtc = DateTime.UtcNow;
            entity.ModificadoPorUsuario = string.IsNullOrWhiteSpace(model.ModificadoPorUsuario) ? "SYSTEM" : model.ModificadoPorUsuario.Trim();
            await _uow.SaveChangesAsync(cancellationToken);
        }

        public async Task InactivarAsync(int idCiudad, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Ciudades.ObtenerParaActualizarAsync(idCiudad)
                ?? throw new KeyNotFoundException($"Ciudad {idCiudad} no encontrada.");

            entity.EstadoCiudad = CatalogoEstados.Inactivo;
            entity.EsEliminado = false;
            entity.FechaModificacionUtc = DateTime.UtcNow;
            entity.ModificadoPorUsuario = "SYSTEM";
            await _uow.SaveChangesAsync(cancellationToken);
        }
    }
}
