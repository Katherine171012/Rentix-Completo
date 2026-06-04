using MicroservicioAutosDataManagement.Interfaces;
using MicroservicioAutosDataManagement.Mappers;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Services
{
    public class ReservaExtraDataService : IReservaExtraDataService
    {
        private readonly IUnitOfWork _uow;

        public ReservaExtraDataService(IUnitOfWork uow) => _uow = uow;

        public async Task<ReservaExtraDataModel?> ObtenerPorIdAsync(int idReservaXExtra, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.ReservasExtras.ObtenerPorIdAsync(idReservaXExtra);
            return entity is null ? null : ReservaExtraDataMapper.ToDataModel(entity);
        }

        public async Task<List<ReservaExtraDataModel>> ListarPorReservaAsync(int idReserva, CancellationToken cancellationToken = default)
        {
            var entities = await _uow.ReservasExtras.ListarPorReservaAsync(idReserva);
            return entities.Select(ReservaExtraDataMapper.ToDataModel).ToList();
        }

        public async Task<ReservaExtraDataModel> CrearAsync(ReservaExtraDataModel model, CancellationToken cancellationToken = default)
        {
            var entity = ReservaExtraDataMapper.ToEntity(model);
            await _uow.ReservasExtras.InsertarAsync(entity);
            await _uow.SaveChangesAsync(cancellationToken);
            return ReservaExtraDataMapper.ToDataModel(entity);
        }

        public async Task EliminarAsync(int idReservaXExtra, CancellationToken cancellationToken = default)
        {
            await _uow.ReservasExtras.EliminarAsync(idReservaXExtra);
            await _uow.SaveChangesAsync(cancellationToken);
        }

        public async Task EliminarPorReservaAsync(int idReserva, CancellationToken cancellationToken = default)
        {
            await _uow.ReservasExtras.EliminarPorReservaAsync(idReserva);
            await _uow.SaveChangesAsync(cancellationToken);
        }
    }
}
