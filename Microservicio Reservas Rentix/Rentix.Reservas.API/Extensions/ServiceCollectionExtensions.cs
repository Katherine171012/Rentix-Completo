using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Rentix.Reservas.Business.Integrations;
using Rentix.Reservas.Business.Models.Settings;
using Rentix.Reservas.Business.Interfaces;
using Rentix.Reservas.Business.Services;
using Rentix.Reservas.DataAccess.Context;
using Rentix.Reservas.DataManagement.Interfaces;
using Rentix.Reservas.DataManagement.Services;

namespace Rentix.Reservas.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRentixReservasServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException(
                "La cadena de conexion 'DefaultConnection' no esta configurada. En Azure use ConnectionStrings__DefaultConnection.");

        services.AddDbContext<RentixReservasDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.CommandTimeout(120);
                npgsql.EnableRetryOnFailure(maxRetryCount: 1);
            }));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IReservaDataService, ReservaDataService>();
        services.AddScoped<IFacturaDataService, FacturaDataService>();
        services.AddScoped<IReservaConductorDataService, ReservaConductorDataService>();
        services.AddScoped<IReservaExtraDataService, ReservaExtraDataService>();

        services.Configure<ReservasLegacyOptions>(configuration.GetSection(ReservasLegacyOptions.SectionName));
        services
            .AddOptions<BookingIntegrationsOptions>()
            .Bind(configuration.GetSection(BookingIntegrationsOptions.SectionName))
            .ValidateOnStart();
        services.AddSingleton<IValidateOptions<BookingIntegrationsOptions>, BookingIntegrationsOptionsValidator>();
        services.AddHttpClient(BookingIntegracionesHttpService.HttpClientName)
            .ConfigureHttpClient((sp, client) =>
            {
                var seconds = sp.GetRequiredService<IOptions<BookingIntegrationsOptions>>().Value.HttpTimeoutSeconds;
                client.Timeout = TimeSpan.FromSeconds(Math.Clamp(seconds, 30, 600));
            });
        services.AddScoped<IBookingIntegracionesService, BookingIntegracionesHttpService>();
        services.AddScoped<IBookingReservaService, BookingReservaService>();
        services.AddScoped<IReservaService, ReservaService>();
        services.AddScoped<IFacturaService, FacturaService>();
        services.AddScoped<IReservaConductorService, ReservaConductorService>();
        services.AddScoped<IReservaExtraService, ReservaExtraService>();

        return services;
    }
}
