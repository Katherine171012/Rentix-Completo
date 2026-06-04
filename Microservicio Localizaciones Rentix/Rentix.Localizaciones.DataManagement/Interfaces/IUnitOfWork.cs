using Rentix.Localizaciones.DataAccess.Repositories.Interfaces;

namespace Rentix.Localizaciones.DataManagement.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IPaisRepository Paises { get; }
    ICiudadRepository Ciudades { get; }
    ILocalizacionRepository Localizaciones { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
