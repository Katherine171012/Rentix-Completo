using MicroservicioAutosDataAccess.Repositories.Interfaces;

namespace MicroservicioAutosDataManagement.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        // Catálogos
        IPaisRepository Paises { get; }
        ICiudadRepository Ciudades { get; }
        IMarcaVehiculoRepository MarcasVehiculos { get; }
        ICategoriaVehiculoRepository CategoriasVehiculos { get; }

        // Operacionales
        ILocalizacionRepository Localizaciones { get; }
        IConductorRepository Conductores { get; }
        IVehiculoRepository Vehiculos { get; }
        IExtraRepository Extras { get; }
        IClienteRepository Clientes { get; }

        // Transaccionales
        IReservaRepository Reservas { get; }
        IReservaExtraRepository ReservasExtras { get; }
        IReservaConductorRepository ReservasConductores { get; }
        IFacturaRepository Facturas { get; }

        // Seguridad
        IUsuarioRepository Usuarios { get; }
        IRolRepository Roles { get; }
        IUsuarioRolRepository UsuariosRoles { get; }

        // Auditoría
        IAuditoriaRepository Auditorias { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        /// <summary>Ejecuta la operación dentro de una transacción; la operación debe llamar a <see cref="SaveChangesAsync"/> cuando corresponda.</summary>
        Task<TResult> ExecuteInTransactionAsync<TResult>(
            Func<Task<TResult>> operation,
            CancellationToken cancellationToken = default);
    }
}
