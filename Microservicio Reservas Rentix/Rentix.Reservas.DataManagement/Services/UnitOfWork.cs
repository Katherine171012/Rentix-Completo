using Rentix.Reservas.DataAccess.Context;
using Rentix.Reservas.DataAccess.Repositories;
using Rentix.Reservas.DataAccess.Repositories.Interfaces;
using Rentix.Reservas.DataManagement.Interfaces;

namespace Rentix.Reservas.DataManagement.Services;

public class UnitOfWork : IUnitOfWork
{
    private readonly RentixReservasDbContext _context;
    private bool _disposed;

    public IReservaRepository Reservas { get; }
    public IFacturaRepository Facturas { get; }
    public IReservaConductorRepository ReservasConductores { get; }
    public IReservaExtraRepository ReservasExtras { get; }

    public UnitOfWork(RentixReservasDbContext context)
    {
        _context = context;
        Reservas = new ReservaRepository(context);
        Facturas = new FacturaRepository(context);
        ReservasConductores = new ReservaConductorRepository(context);
        ReservasExtras = new ReservaExtraRepository(context);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);

    public void Dispose()
    {
        if (!_disposed)
        {
            _context.Dispose();
            _disposed = true;
        }

        GC.SuppressFinalize(this);
    }
}
