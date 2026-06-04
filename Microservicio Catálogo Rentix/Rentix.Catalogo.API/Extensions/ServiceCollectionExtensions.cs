using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Rentix.Catalogo.Business.Integrations;
using Rentix.Catalogo.Business.Interfaces;
using Rentix.Catalogo.Business.Models.Settings;
using Rentix.Catalogo.Business.Services;
using Rentix.Catalogo.DataAccess.Context;
using Rentix.Catalogo.DataManagement.Interfaces;
using Rentix.Catalogo.DataManagement.Services;

namespace Rentix.Catalogo.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRentixCatalogoServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("La cadena de conexion 'DefaultConnection' no esta configurada.");

        services.AddDbContext<RentixCatalogoDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.CommandTimeout(30);
                npgsql.EnableRetryOnFailure(maxRetryCount: 1);
            }));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICategoriaVehiculoDataService, CategoriaVehiculoDataService>();
        services.AddScoped<IMarcaVehiculoDataService, MarcaVehiculoDataService>();
        services.AddScoped<IExtraDataService, ExtraDataService>();
        services.AddScoped<IVehiculoDataService, VehiculoDataService>();

        services.AddScoped<ICategoriaVehiculoService, CategoriaVehiculoService>();
        services.AddScoped<IMarcaVehiculoService, MarcaVehiculoService>();
        services.AddScoped<IExtraService, ExtraService>();
        services.AddScoped<IVehiculoService, VehiculoService>();
        services.Configure<BookingIntegrationsOptions>(configuration.GetSection(BookingIntegrationsOptions.SectionName));
        services.AddHttpClient(LocalizacionesBookingLookupHttp.HttpClientName)
            .ConfigureHttpClient((sp, client) =>
            {
                var seconds = sp.GetRequiredService<IOptions<BookingIntegrationsOptions>>().Value.HttpTimeoutSeconds;
                client.Timeout = TimeSpan.FromSeconds(Math.Clamp(seconds, 30, 600));
            });
        services.AddScoped<ILocalizacionesBookingLookup, LocalizacionesBookingLookupHttp>();
        services.AddScoped<IBookingCatalogoService, BookingCatalogoService>();

        return services;
    }
}
