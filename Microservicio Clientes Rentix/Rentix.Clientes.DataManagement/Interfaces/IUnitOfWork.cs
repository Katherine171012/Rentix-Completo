using Rentix.Clientes.DataAccess.Repositories.Interfaces;

namespace Rentix.Clientes.DataManagement.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IClienteRepository Clientes { get; }
    IConductorRepository Conductores { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
