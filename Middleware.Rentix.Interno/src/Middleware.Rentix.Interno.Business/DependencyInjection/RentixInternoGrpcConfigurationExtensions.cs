using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Middleware.Rentix.Interno.Business.Settings;

namespace Middleware.Rentix.Interno.Business.DependencyInjection;

public static class RentixInternoGrpcConfigurationExtensions
{
    public static IServiceCollection AddRentixInternoGrpcOptions(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<RentixInternoGrpcOptions>()
            .Bind(configuration.GetSection(RentixInternoGrpcOptions.SectionName))
            .PostConfigure<IConfiguration>((grpc, config) =>
            {
                var environment = config["ASPNETCORE_ENVIRONMENT"] ?? Environments.Production;
                var isDevelopment = string.Equals(
                    environment,
                    Environments.Development,
                    StringComparison.OrdinalIgnoreCase);

                var reservasRest = config[$"{RentixInternoServicesOptions.SectionName}:ReservasBaseUrl"];

                if (RentixInternoGrpcAddressResolver.TryResolve(
                        grpc.ReservasAddress,
                        reservasRest,
                        isDevelopment,
                        out var resolved,
                        out var note))
                {
                    grpc.ReservasAddress = resolved;
                }

                if (!string.IsNullOrWhiteSpace(note))
                    grpc.ResolutionNote = note;
            });

        services.AddSingleton<IValidateOptions<RentixInternoGrpcOptions>, RentixInternoGrpcOptionsValidator>();
        return services;
    }

    public static void LogRentixInternoGrpcConfiguration(this IServiceProvider services)
    {
        var logger = services.GetRequiredService<ILoggerFactory>()
            .CreateLogger("RentixInternoGrpc.Configuration");
        var options = services.GetRequiredService<IOptions<RentixInternoGrpcOptions>>().Value;

        if (!string.IsNullOrWhiteSpace(options.ResolutionNote))
            logger.LogWarning("{ResolutionNote}", options.ResolutionNote);

        logger.LogInformation(
            "RentixInternoGrpc: Enabled={Enabled}, FallbackToRest={FallbackToRest}, DeadlineSeconds={DeadlineSeconds}, ConnectTimeoutSeconds={ConnectTimeoutSeconds}, ReservasAddress={ReservasAddress}",
            options.Enabled,
            options.FallbackToRest,
            options.DeadlineSeconds,
            options.ConnectTimeoutSeconds,
            string.IsNullOrWhiteSpace(options.ReservasAddress) ? "(vacío)" : options.ReservasAddress);

        if (options.Enabled && string.IsNullOrWhiteSpace(options.ReservasAddress))
        {
            logger.LogError(
                "RentixInternoGrpc está habilitado pero ReservasAddress está vacío. Configure RentixInternoGrpc__ReservasAddress " +
                "o RentixInternoServices__ReservasBaseUrl (HTTPS, sin localhost).");
        }
    }
}
