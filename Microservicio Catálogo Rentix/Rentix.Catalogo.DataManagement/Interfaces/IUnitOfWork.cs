using Rentix.Catalogo.DataAccess.Repositories.Interfaces;

namespace Rentix.Catalogo.DataManagement.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ICategoriaVehiculoRepository CategoriasVehiculos { get; }
    IMarcaVehiculoRepository MarcasVehiculos { get; }
    IExtraRepository Extras { get; }
    IVehiculoRepository Vehiculos { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
