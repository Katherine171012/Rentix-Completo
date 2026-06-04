using Rentix.Localizaciones.DataAccess.Context;
using Rentix.Localizaciones.DataAccess.Repositories;
using Rentix.Localizaciones.DataAccess.Repositories.Interfaces;
using Rentix.Localizaciones.DataManagement.Interfaces;

namespace Rentix.Localizaciones.DataManagement.Services;

public class UnitOfWork : IUnitOfWork
{
    private readonly RentixLocalizacionesDbContext _context;
    private bool _disposed;

    public UnitOfWork(RentixLocalizacionesDbContext context)
    {
        _context = context;
        Paises = new PaisRepository(_context);
        Ciudades = new CiudadRepository(_context);
        Localizaciones = new LocalizacionRepository(_context);
    }

    public IPaisRepository Paises { get; }
    public ICiudadRepository Ciudades { get; }
    public ILocalizacionRepository Localizaciones { get; }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await _context.SaveChangesAsync(cancellationToken);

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
