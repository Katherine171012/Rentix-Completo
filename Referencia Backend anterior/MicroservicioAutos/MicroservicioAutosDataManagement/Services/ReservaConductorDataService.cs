using MicroservicioAutosDataManagement.Interfaces;
using MicroservicioAutosDataManagement.Mappers;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Services
{
    public class ReservaConductorDataService : IReservaConductorDataService
    {
        private readonly IUnitOfWork _uow;

        public ReservaConductorDataService(IUnitOfWork uow) => _uow = uow;

        public async Task<ReservaConductorDataModel?> ObtenerPorIdAsync(int idReservaXConductor, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.ReservasConductores.ObtenerPorIdAsync(idReservaXConductor);
            return entity is null ? null : ReservaConductorDataMapper.ToDataModel(entity);
        }

        public async Task<List<ReservaConductorDataModel>> ListarPorReservaAsync(int idReserva, CancellationToken cancellationToken = default)
        {
            var entities = await _uow.ReservasConductores.ListarPorReservaAsync(idReserva);
            return entities.Select(ReservaConductorDataMapper.ToDataModel).ToList();
        }

        public async Task<ReservaConductorDataModel?> ObtenerConductorPrincipalAsync(int idReserva, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.ReservasConductores.ObtenerConductorPrincipalAsync(idReserva);
            return entity is null ? null : ReservaConductorDataMapper.ToDataModel(entity);
        }

        public async Task QuitarMarcaPrincipalEnReservaAsync(int idReserva, CancellationToken cancellationToken = default)
        {
            await _uow.ReservasConductores.QuitarMarcaPrincipalEnReservaAsync(idReserva);
            await _uow.SaveChangesAsync(cancellationToken);
        }

        public async Task<ReservaConductorDataModel> CrearAsync(ReservaConductorDataModel model, CancellationToken cancellationToken = default)
        {
            var entity = ReservaConductorDataMapper.ToEntity(model);
            await _uow.ReservasConductores.InsertarAsync(entity);
            await _uow.SaveChangesAsync(cancellationToken);
            return ReservaConductorDataMapper.ToDataModel(entity);
        }

        public async Task EliminarAsync(int idReservaXConductor, CancellationToken cancellationToken = default)
        {
            await _uow.ReservasConductores.EliminarAsync(idReservaXConductor);
            await _uow.SaveChangesAsync(cancellationToken);
        }

        public async Task EliminarPorReservaAsync(int idReserva, CancellationToken cancellationToken = default)
        {
            await _uow.ReservasConductores.EliminarPorReservaAsync(idReserva);
            await _uow.SaveChangesAsync(cancellationToken);
        }
    }
}
