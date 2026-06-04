using Microsoft.EntityFrameworkCore;
using Rentix.Reservas.DataAccess.Configurations;
using Rentix.Reservas.DataAccess.Entities;
using Rentix.Reservas.DataAccess.Extensions;

namespace Rentix.Reservas.DataAccess.Context;

public class RentixReservasDbContext : DbContext
{
    public RentixReservasDbContext(DbContextOptions<RentixReservasDbContext> options)
        : base(options)
    {
    }

    public DbSet<ReservaEntity> Reservas => Set<ReservaEntity>();
    public DbSet<FacturaEntity> Facturas => Set<FacturaEntity>();
    public DbSet<ReservaConductorEntity> ReservasConductores => Set<ReservaConductorEntity>();
    public DbSet<ReservaExtraEntity> ReservasExtras => Set<ReservaExtraEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("public");
        modelBuilder.ApplyConfiguration(new ReservaConfiguration());
        modelBuilder.ApplyConfiguration(new FacturaConfiguration());
        modelBuilder.ApplyConfiguration(new ReservaConductorConfiguration());
        modelBuilder.ApplyConfiguration(new ReservaExtraConfiguration());
        modelBuilder.ApplyUtcDateTimeColumns();
    }
}
