using Microsoft.EntityFrameworkCore;
using Rentix.Localizaciones.DataAccess.Configurations;
using Rentix.Localizaciones.DataAccess.Entities;
using Rentix.Localizaciones.DataAccess.Extensions;

namespace Rentix.Localizaciones.DataAccess.Context;

public class RentixLocalizacionesDbContext : DbContext
{
    public RentixLocalizacionesDbContext(DbContextOptions<RentixLocalizacionesDbContext> options)
        : base(options)
    {
    }

    public DbSet<PaisEntity> Paises => Set<PaisEntity>();
    public DbSet<CiudadEntity> Ciudades => Set<CiudadEntity>();
    public DbSet<LocalizacionEntity> Localizaciones => Set<LocalizacionEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new PaisConfiguration());
        modelBuilder.ApplyConfiguration(new CiudadConfiguration());
        modelBuilder.ApplyConfiguration(new LocalizacionConfiguration());
        modelBuilder.ApplyUtcDateTimeColumns();
    }
}
