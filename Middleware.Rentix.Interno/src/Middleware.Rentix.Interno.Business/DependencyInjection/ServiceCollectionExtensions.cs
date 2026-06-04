using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Middleware.Rentix.Interno.Business.Clients;

namespace Middleware.Rentix.Interno.Business.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMiddlewareRentixInternoBusiness(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddRentixInternoServicesOptions(configuration);
        services.AddRentixInternoHttpClients();
        services.AddScoped<IInternoRequestProxy, InternoRequestProxy>();
        return services;
    }
}
