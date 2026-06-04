using Middleware.Rentix.Api.Clients;
using Middleware.Rentix.Api.GrpcClients;
using Middleware.Rentix.Api.Interfaces;
using Middleware.Rentix.Business.Clients.Http;
using Middleware.Rentix.Business.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Middleware.Rentix.Api.Extensions;

public static class GrpcExtensions
{
    public static IServiceCollection AddRentixGrpcClients(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddRentixGrpcOptions(configuration);

        services.AddSingleton<IReservasGrpcClient, ReservasGrpcClient>();

        services.TryAddScoped<ReservasBookingRestClient>();
        services.AddScoped<IReservasBookingRestClient, ReservasBookingClient>();

        return services;
    }
}
