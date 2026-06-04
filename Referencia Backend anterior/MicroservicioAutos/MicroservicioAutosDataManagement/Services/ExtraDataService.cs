using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Interfaces;
using MicroservicioAutosDataManagement.Mappers;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Services
{
    public class ExtraDataService : IExtraDataService
    {
        private readonly IUnitOfWork _uow;

        public ExtraDataService(IUnitOfWork uow) => _uow = uow;

        public async Task<ExtraDataModel?> ObtenerPorIdAsync(int idExtra, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Extras.ObtenerPorIdAsync(idExtra);
            return entity is null ? null : ExtraDataMapper.ToDataModel(entity);
        }

        public async Task<ExtraDataModel?> ObtenerPorCodigoAsync(string codigoExtra, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Extras.ObtenerPorCodigoAsync(codigoExtra);
            return entity is null ? null : ExtraDataMapper.ToDataModel(entity);
        }

        public async Task<List<ExtraDataModel>> ListarAsync(bool soloActivos = false, CancellationToken cancellationToken = default)
        {
            var entities = await _uow.Extras.ListarAsync(soloActivos);
            return entities.Select(ExtraDataMapper.ToDataModel).ToList();
        }

        public Task<bool> ExisteCodigoNormalizadoAsync(string codigo, int? excludeIdExtra, CancellationToken cancellationToken = default) =>
            _uow.Extras.ExisteCodigoNormalizadoAsync(codigo, excludeIdExtra);

        public Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdExtra, CancellationToken cancellationToken = default) =>
            _uow.Extras.ExisteNombreNormalizadoAsync(nombre, excludeIdExtra);

        public async Task<ExtraDataModel> CrearAsync(ExtraDataModel model, CancellationToken cancellationToken = default)
        {
            var entity = ExtraDataMapper.ToEntity(model);
            entity.EstadoExtra = CatalogoEstados.Activo;
            entity.EsEliminado = false;
            await _uow.Extras.InsertarAsync(entity);
            await _uow.SaveChangesAsync(cancellationToken);
            return ExtraDataMapper.ToDataModel(entity);
        }

        public async Task ActualizarAsync(ExtraDataModel model, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Extras.ObtenerParaActualizarAsync(model.IdExtra)
                ?? throw new KeyNotFoundException($"Extra {model.IdExtra} no encontrado.");

            entity.NombreExtra = model.NombreExtra;
            entity.DescripcionExtra = model.DescripcionExtra;
            entity.ValorFijo = model.ValorFijo;
            entity.EstadoExtra = model.EstadoExtra;
            await _uow.SaveChangesAsync(cancellationToken);
        }

        public async Task EliminarLogicoAsync(int idExtra, CancellationToken cancellationToken = default)
        {
            await _uow.Extras.EliminarAsync(idExtra);
            await _uow.SaveChangesAsync(cancellationToken);
        }
    }
}
