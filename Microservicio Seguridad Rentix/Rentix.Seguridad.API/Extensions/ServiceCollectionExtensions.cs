using Microsoft.EntityFrameworkCore;
using Rentix.Seguridad.Business.Interfaces;
using Rentix.Seguridad.Business.Services;
using Rentix.Seguridad.DataAccess.Context;
using Rentix.Seguridad.DataManagement.Interfaces;
using Rentix.Seguridad.DataManagement.Services;

namespace Rentix.Seguridad.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRentixSeguridadServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("La cadena de conexion 'DefaultConnection' no esta configurada.");

        services.AddDbContext<RentixSeguridadDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.CommandTimeout(120);
                npgsql.EnableRetryOnFailure(maxRetryCount: 3);
            }));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IUsuarioDataService, UsuarioDataService>();
        services.AddScoped<IRolDataService, RolDataService>();
        services.AddScoped<IUsuarioRolDataService, UsuarioRolDataService>();
        services.AddScoped<IAuditoriaDataService, AuditoriaDataService>();

        services.AddScoped<IPasswordHasherService, PasswordHasherService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();

        services.AddScoped<IUsuarioService, UsuarioService>();
        services.AddScoped<IRolService, RolService>();
        services.AddScoped<IUsuarioRolService, UsuarioRolService>();
        services.AddScoped<IAuditoriaService, AuditoriaService>();

        return services;
    }
}
