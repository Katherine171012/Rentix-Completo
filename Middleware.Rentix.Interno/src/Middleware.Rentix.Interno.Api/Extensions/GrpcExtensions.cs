using Middleware.Rentix.Interno.Api.Clients;
using Middleware.Rentix.Interno.Api.GrpcClients;
using Middleware.Rentix.Interno.Business.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Middleware.Rentix.Interno.Api.Extensions;

public static class GrpcExtensions
{
    public static IServiceCollection AddRentixInternoGrpcClients(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddRentixInternoGrpcOptions(configuration);
        services.AddSingleton<IReservasInternoGrpcClient, ReservasInternoGrpcClient>();
        services.TryAddScoped<IReservasInternoClient, ReservasInternoClient>();
        return services;
    }
}
