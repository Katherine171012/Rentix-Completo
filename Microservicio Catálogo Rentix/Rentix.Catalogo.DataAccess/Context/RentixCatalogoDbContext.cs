using Microsoft.EntityFrameworkCore;
using Rentix.Catalogo.DataAccess.Configurations;
using Rentix.Catalogo.DataAccess.Entities;
using Rentix.Catalogo.DataAccess.Extensions;

namespace Rentix.Catalogo.DataAccess.Context;

public class RentixCatalogoDbContext : DbContext
{
    public RentixCatalogoDbContext(DbContextOptions<RentixCatalogoDbContext> options)
        : base(options)
    {
    }

    public DbSet<CategoriaVehiculoEntity> CategoriasVehiculos => Set<CategoriaVehiculoEntity>();
    public DbSet<MarcaVehiculoEntity> MarcasVehiculos => Set<MarcaVehiculoEntity>();
    public DbSet<ExtraEntity> Extras => Set<ExtraEntity>();
    public DbSet<VehiculoEntity> Vehiculos => Set<VehiculoEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("public");
        modelBuilder.ApplyConfiguration(new CategoriaVehiculoConfiguration());
        modelBuilder.ApplyConfiguration(new MarcaVehiculoConfiguration());
        modelBuilder.ApplyConfiguration(new ExtraConfiguration());
        modelBuilder.ApplyConfiguration(new VehiculoConfiguration());
        modelBuilder.ApplyUtcDateTimeColumns();
    }
}
