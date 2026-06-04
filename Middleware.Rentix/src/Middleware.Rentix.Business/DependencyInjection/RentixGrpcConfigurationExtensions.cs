using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Middleware.Rentix.Business.Settings;

namespace Middleware.Rentix.Business.DependencyInjection;

public static class RentixGrpcConfigurationExtensions
{
    public static IServiceCollection AddRentixGrpcOptions(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<RentixGrpcOptions>()
            .Bind(configuration.GetSection(RentixGrpcOptions.SectionName))
            .PostConfigure<IConfiguration>((grpc, config) =>
            {
                var environment = config["ASPNETCORE_ENVIRONMENT"] ?? Environments.Production;
                var isDevelopment = string.Equals(
                    environment,
                    Environments.Development,
                    StringComparison.OrdinalIgnoreCase);

                var reservasRest = config[$"{RentixServicesOptions.SectionName}:ReservasBaseUrl"];

                if (RentixGrpcAddressResolver.TryResolve(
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

        // Sin ValidateOnStart: evita HTTP 500.30 si Azure aún no tiene todas las variables gRPC.
        services.AddSingleton<IValidateOptions<RentixGrpcOptions>, RentixGrpcOptionsValidator>();
        return services;
    }

    public static void LogRentixGrpcConfiguration(this IServiceProvider services)
    {
        var logger = services.GetRequiredService<ILoggerFactory>()
            .CreateLogger("RentixGrpc.Configuration");
        var options = services.GetRequiredService<IOptions<RentixGrpcOptions>>().Value;

        if (!string.IsNullOrWhiteSpace(options.ResolutionNote))
            logger.LogWarning("{ResolutionNote}", options.ResolutionNote);

        logger.LogInformation(
            "RentixGrpc: Enabled={Enabled}, FallbackToRest={FallbackToRest}, DeadlineSeconds={DeadlineSeconds}, ConnectTimeoutSeconds={ConnectTimeoutSeconds}, ReservasAddress={ReservasAddress}",
            options.Enabled,
            options.FallbackToRest,
            options.DeadlineSeconds,
            options.ConnectTimeoutSeconds,
            string.IsNullOrWhiteSpace(options.ReservasAddress) ? "(vacío)" : options.ReservasAddress);

        if (options.Enabled && string.IsNullOrWhiteSpace(options.ReservasAddress))
        {
            logger.LogError(
                "RentixGrpc está habilitado pero ReservasAddress está vacío. Configure RentixGrpc__ReservasAddress " +
                "o RentixServices__ReservasBaseUrl (HTTPS, sin localhost).");
        }
    }
}
