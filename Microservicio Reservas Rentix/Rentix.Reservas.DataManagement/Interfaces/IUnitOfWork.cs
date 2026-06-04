using Rentix.Reservas.DataAccess.Repositories.Interfaces;

namespace Rentix.Reservas.DataManagement.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IReservaRepository Reservas { get; }
    IFacturaRepository Facturas { get; }
    IReservaConductorRepository ReservasConductores { get; }
    IReservaExtraRepository ReservasExtras { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
