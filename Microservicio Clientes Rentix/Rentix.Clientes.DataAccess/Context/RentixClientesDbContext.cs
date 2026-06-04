using Microsoft.EntityFrameworkCore;
using Rentix.Clientes.DataAccess.Configurations;
using Rentix.Clientes.DataAccess.Entities;
using Rentix.Clientes.DataAccess.Extensions;

namespace Rentix.Clientes.DataAccess.Context;

public class RentixClientesDbContext : DbContext
{
    public RentixClientesDbContext(DbContextOptions<RentixClientesDbContext> options)
        : base(options)
    {
    }

    public DbSet<ClienteEntity> Clientes => Set<ClienteEntity>();
    public DbSet<ConductorEntity> Conductores => Set<ConductorEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("public");
        modelBuilder.ApplyConfiguration(new ClienteConfiguration());
        modelBuilder.ApplyConfiguration(new ConductorConfiguration());
        modelBuilder.ApplyUtcDateTimeColumns();
    }
}
