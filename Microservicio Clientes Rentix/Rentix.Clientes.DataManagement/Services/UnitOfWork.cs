using Rentix.Clientes.DataAccess.Context;
using Rentix.Clientes.DataAccess.Repositories;
using Rentix.Clientes.DataAccess.Repositories.Interfaces;
using Rentix.Clientes.DataManagement.Interfaces;

namespace Rentix.Clientes.DataManagement.Services;

public class UnitOfWork : IUnitOfWork
{
    private readonly RentixClientesDbContext _context;
    private bool _disposed;

    public IClienteRepository Clientes { get; }
    public IConductorRepository Conductores { get; }

    public UnitOfWork(RentixClientesDbContext context)
    {
        _context = context;
        Clientes = new ClienteRepository(context);
        Conductores = new ConductorRepository(context);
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
