using Microsoft.EntityFrameworkCore;
using Rentix.Clientes.Business.Interfaces;
using Rentix.Clientes.Business.Services;
using Rentix.Clientes.DataAccess.Context;
using Rentix.Clientes.DataManagement.Interfaces;
using Rentix.Clientes.DataManagement.Services;

namespace Rentix.Clientes.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRentixClientesServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("La cadena de conexion 'DefaultConnection' no esta configurada.");

        services.AddDbContext<RentixClientesDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.CommandTimeout(120);
                npgsql.EnableRetryOnFailure(maxRetryCount: 1);
            }));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IClienteDataService, ClienteDataService>();
        services.AddScoped<IConductorDataService, ConductorDataService>();

        services.AddScoped<IClienteService, ClienteService>();
        services.AddScoped<IConductorService, ConductorService>();

        return services;
    }
}
