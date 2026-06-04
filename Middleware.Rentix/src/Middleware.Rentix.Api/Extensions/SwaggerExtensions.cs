using Microsoft.OpenApi.Models;



namespace Middleware.Rentix.Api.Extensions;



public static class SwaggerExtensions

{

    private const string BookingRoutePrefix = "api/v2/booking";

    public static IServiceCollection AddRentixMiddlewareSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Rentix Middleware — API Booking pública",
                Version = "v2",
                Description =
                    "Bus orquestador Rentix. Expone únicamente los endpoints del contrato Booking V2. " +
                    "Acceso público sin JWT: el cliente externo no envía Authorization. " +
                    "El middleware invoca microservicios con el header X-Internal-Service-Key (InternalServiceKey en configuración)."
            });

            options.DocInclusionPredicate((_, apiDesc) =>
                apiDesc.RelativePath?.StartsWith(BookingRoutePrefix, StringComparison.OrdinalIgnoreCase) == true);

            options.TagActionsBy(api =>
            {
                if (api.GroupName is not null)
                    return new[] { api.GroupName };

                return new[] { "Booking — Bus Rentix" };
            });
        });

        return services;
    }
}


