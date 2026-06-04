using Microsoft.EntityFrameworkCore;
using MicroservicioAutosDataAccess.Configurations;
using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Context
{
    public class MicroservicioAutosDbContext : DbContext
    {
        public MicroservicioAutosDbContext(DbContextOptions<MicroservicioAutosDbContext> options)
            : base(options)
        {
        }

        // ─── Catálogos ──────────────────────────────────────
        public DbSet<PaisEntity> Paises { get; set; } = null!;
        public DbSet<CiudadEntity> Ciudades { get; set; } = null!;
        public DbSet<MarcaVehiculoEntity> MarcasVehiculos { get; set; } = null!;
        public DbSet<CategoriaVehiculoEntity> CategoriasVehiculos { get; set; } = null!;

        // ─── Operacionales ──────────────────────────────────
        public DbSet<LocalizacionEntity> Localizaciones { get; set; } = null!;
        public DbSet<ConductorEntity> Conductores { get; set; } = null!;
        public DbSet<VehiculoEntity> Vehiculos { get; set; } = null!;
        public DbSet<ExtraEntity> Extras { get; set; } = null!;
        public DbSet<ClienteEntity> Clientes { get; set; } = null!;

        // ─── Transaccionales ────────────────────────────────
        public DbSet<ReservaEntity> Reservas { get; set; } = null!;
        public DbSet<ReservaExtraEntity> ReservasExtras { get; set; } = null!;
        public DbSet<ReservaConductorEntity> ReservasConductores { get; set; } = null!;
        public DbSet<FacturaEntity> Facturas { get; set; } = null!;

        // ─── Seguridad ──────────────────────────────────────
        public DbSet<UsuarioAppEntity> UsuariosApp { get; set; } = null!;
        public DbSet<RolEntity> Roles { get; set; } = null!;
        public DbSet<UsuarioRolEntity> UsuariosRoles { get; set; } = null!;

        // ─── Auditoría ──────────────────────────────────────
        public DbSet<AuditoriaEntity> Auditorias { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Catálogos
            modelBuilder.ApplyConfiguration(new PaisConfiguration());
            modelBuilder.ApplyConfiguration(new CiudadConfiguration());
            modelBuilder.ApplyConfiguration(new MarcaVehiculoConfiguration());
            modelBuilder.ApplyConfiguration(new CategoriaVehiculoConfiguration());

            // Operacionales
            modelBuilder.ApplyConfiguration(new LocalizacionConfiguration());
            modelBuilder.ApplyConfiguration(new ConductorConfiguration());
            modelBuilder.ApplyConfiguration(new VehiculoConfiguration());
            modelBuilder.ApplyConfiguration(new ExtraConfiguration());
            modelBuilder.ApplyConfiguration(new ClienteConfiguration());

            // Transaccionales
            modelBuilder.ApplyConfiguration(new ReservaConfiguration());
            modelBuilder.ApplyConfiguration(new ReservaExtraConfiguration());
            modelBuilder.ApplyConfiguration(new ReservaConductorConfiguration());
            modelBuilder.ApplyConfiguration(new FacturaConfiguration());

            // Seguridad
            modelBuilder.ApplyConfiguration(new UsuarioAppConfiguration());
            modelBuilder.ApplyConfiguration(new RolConfiguration());
            modelBuilder.ApplyConfiguration(new UsuarioRolConfiguration());

            // Auditoría
            modelBuilder.ApplyConfiguration(new AuditoriaConfiguration());
        }
    }
}
