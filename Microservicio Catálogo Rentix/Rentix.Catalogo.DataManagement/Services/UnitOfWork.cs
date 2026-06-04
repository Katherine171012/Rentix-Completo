using Rentix.Catalogo.DataAccess.Context;
using Rentix.Catalogo.DataAccess.Repositories;
using Rentix.Catalogo.DataAccess.Repositories.Interfaces;
using Rentix.Catalogo.DataManagement.Interfaces;

namespace Rentix.Catalogo.DataManagement.Services;

public class UnitOfWork : IUnitOfWork
{
    private readonly RentixCatalogoDbContext _context;
    private bool _disposed;

    public ICategoriaVehiculoRepository CategoriasVehiculos { get; }
    public IMarcaVehiculoRepository MarcasVehiculos { get; }
    public IExtraRepository Extras { get; }
    public IVehiculoRepository Vehiculos { get; }

    public UnitOfWork(RentixCatalogoDbContext context)
    {
        _context = context;
        CategoriasVehiculos = new CategoriaVehiculoRepository(context);
        MarcasVehiculos = new MarcaVehiculoRepository(context);
        Extras = new ExtraRepository(context);
        Vehiculos = new VehiculoRepository(context);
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
