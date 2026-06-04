using Microsoft.EntityFrameworkCore;
using Rentix.Seguridad.DataAccess.Configurations;
using Rentix.Seguridad.DataAccess.Entities;
using Rentix.Seguridad.DataAccess.Extensions;

namespace Rentix.Seguridad.DataAccess.Context;

public class RentixSeguridadDbContext : DbContext
{
    public RentixSeguridadDbContext(DbContextOptions<RentixSeguridadDbContext> options)
        : base(options)
    {
    }

    public DbSet<UsuarioAppEntity> UsuariosApp => Set<UsuarioAppEntity>();
    public DbSet<RolEntity> Roles => Set<RolEntity>();
    public DbSet<UsuarioRolEntity> UsuariosRoles => Set<UsuarioRolEntity>();
    public DbSet<AuditoriaEntity> Auditorias => Set<AuditoriaEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("public");
        modelBuilder.ApplyConfiguration(new UsuarioAppConfiguration());
        modelBuilder.ApplyConfiguration(new RolConfiguration());
        modelBuilder.ApplyConfiguration(new UsuarioRolConfiguration());
        modelBuilder.ApplyConfiguration(new AuditoriaConfiguration());
        modelBuilder.ApplyUtcDateTimeColumns();
    }
}
