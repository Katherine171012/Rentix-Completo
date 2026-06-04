using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Rentix.Seguridad.DataAccess.Context;
using Rentix.Seguridad.DataAccess.Repositories;
using Rentix.Seguridad.DataAccess.Repositories.Interfaces;
using Rentix.Seguridad.DataManagement.Interfaces;

namespace Rentix.Seguridad.DataManagement.Services;

public class UnitOfWork : IUnitOfWork
{
    private readonly RentixSeguridadDbContext _context;
    private bool _disposed;

    public IUsuarioAppRepository Usuarios { get; }
    public IRolRepository Roles { get; }
    public IUsuarioRolRepository UsuariosRoles { get; }
    public IAuditoriaRepository Auditorias { get; }

    public UnitOfWork(RentixSeguridadDbContext context)
    {
        _context = context;
        Usuarios = new UsuarioAppRepository(context);
        Roles = new RolRepository(context);
        UsuariosRoles = new UsuarioRolRepository(context);
        Auditorias = new AuditoriaRepository(context);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);

    public Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<Task<TResult>> operation,
        CancellationToken cancellationToken = default)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(UnitOfWork));

        var strategy = _context.Database.CreateExecutionStrategy();
        return strategy.ExecuteAsync<TResult>(
            async ct =>
            {
                await using IDbContextTransaction transaction =
                    await _context.Database.BeginTransactionAsync(ct);
                try
                {
                    var result = await operation();
                    await transaction.CommitAsync(ct);
                    return result;
                }
                catch
                {
                    await transaction.RollbackAsync(ct);
                    throw;
                }
            },
            cancellationToken);
    }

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
