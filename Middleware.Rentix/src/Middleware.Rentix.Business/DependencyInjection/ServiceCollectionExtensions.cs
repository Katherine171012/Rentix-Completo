using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Middleware.Rentix.Business.Clients.Http;
using Middleware.Rentix.Business.Orchestrators;
using Middleware.Rentix.Business.Settings;

namespace Middleware.Rentix.Business.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMiddlewareRentixBusiness(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddRentixServicesOptions(configuration);
        services.AddRentixHttpClients();

        services.AddScoped<ICatalogoBookingRestClient, CatalogoBookingRestClient>();
        services.AddScoped<ILocalizacionesBookingRestClient, LocalizacionesBookingRestClient>();
        services.AddScoped<IClientesInternoRestClient, ClientesInternoRestClient>();

        services.AddScoped<IBookingVehiculosOrchestrator, BookingVehiculosOrchestrator>();
        services.AddScoped<IBookingReservasOrchestrator, BookingReservasOrchestrator>();
        services.AddScoped<IBookingCatalogoProxyOrchestrator, BookingCatalogoProxyOrchestrator>();
        services.AddScoped<IBookingLocalizacionesProxyOrchestrator, BookingLocalizacionesProxyOrchestrator>();

        return services;
    }
}
