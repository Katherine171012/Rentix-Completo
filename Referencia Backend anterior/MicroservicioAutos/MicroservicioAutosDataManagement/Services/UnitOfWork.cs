using MicroservicioAutosDataAccess.Context;
using MicroservicioAutosDataAccess.Repositories;
using MicroservicioAutosDataAccess.Repositories.Interfaces;
using MicroservicioAutosDataManagement.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;

namespace MicroservicioAutosDataManagement.Services
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly MicroservicioAutosDbContext _context;
        private bool _disposed;

        // Catálogos
        public IPaisRepository Paises { get; }
        public ICiudadRepository Ciudades { get; }
        public IMarcaVehiculoRepository MarcasVehiculos { get; }
        public ICategoriaVehiculoRepository CategoriasVehiculos { get; }

        // Operacionales
        public ILocalizacionRepository Localizaciones { get; }
        public IConductorRepository Conductores { get; }
        public IVehiculoRepository Vehiculos { get; }
        public IExtraRepository Extras { get; }
        public IClienteRepository Clientes { get; }

        // Transaccionales
        public IReservaRepository Reservas { get; }
        public IReservaExtraRepository ReservasExtras { get; }
        public IReservaConductorRepository ReservasConductores { get; }
        public IFacturaRepository Facturas { get; }

        // Seguridad
        public IUsuarioRepository Usuarios { get; }
        public IRolRepository Roles { get; }
        public IUsuarioRolRepository UsuariosRoles { get; }

        // Auditoría
        public IAuditoriaRepository Auditorias { get; }

        public UnitOfWork(MicroservicioAutosDbContext context)
        {
            _context = context;

            // Catálogos
            Paises = new PaisRepository(_context);
            Ciudades = new CiudadRepository(_context);
            MarcasVehiculos = new MarcaVehiculoRepository(_context);
            CategoriasVehiculos = new CategoriaVehiculoRepository(_context);

            // Operacionales
            Localizaciones = new LocalizacionRepository(_context);
            Conductores = new ConductorRepository(_context);
            Vehiculos = new VehiculoRepository(_context);
            Extras = new ExtraRepository(_context);
            Clientes = new ClienteRepository(_context);

            // Transaccionales
            Reservas = new ReservaRepository(_context);
            ReservasExtras = new ReservaExtraRepository(_context);
            ReservasConductores = new ReservaConductorRepository(_context);
            Facturas = new FacturaRepository(_context);

            // Seguridad
            Usuarios = new UsuarioRepository(_context);
            Roles = new RolRepository(_context);
            UsuariosRoles = new UsuarioRolRepository(_context);

            // Auditoría
            Auditorias = new AuditoriaRepository(_context);
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<TResult> ExecuteInTransactionAsync<TResult>(
            Func<Task<TResult>> operation,
            CancellationToken cancellationToken = default)
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(UnitOfWork));

            await using IDbContextTransaction transaction =
                await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var result = await operation();
                await transaction.CommitAsync(cancellationToken);
                return result;
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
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
}
