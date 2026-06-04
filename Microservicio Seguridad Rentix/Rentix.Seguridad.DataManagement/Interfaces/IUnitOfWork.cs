using Rentix.Seguridad.DataAccess.Repositories.Interfaces;

namespace Rentix.Seguridad.DataManagement.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IUsuarioAppRepository Usuarios { get; }
    IRolRepository Roles { get; }
    IUsuarioRolRepository UsuariosRoles { get; }
    IAuditoriaRepository Auditorias { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<Task<TResult>> operation,
        CancellationToken cancellationToken = default);
}
