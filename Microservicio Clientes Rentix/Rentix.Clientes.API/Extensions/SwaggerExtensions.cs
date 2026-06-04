using Microsoft.OpenApi.Models;
using Rentix.Clientes.API.Authentication;

namespace Rentix.Clientes.API.Extensions;

public static class SwaggerExtensions
{
    public static IServiceCollection AddRentixSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Rentix.Clientes API",
                Version = "v1",
                Description =
                    "Endpoints interno/booking: el middleware envía el header " +
                    InternalServiceAuthConstants.HeaderName +
                    " (mismo valor que InternalServiceKey en configuración)."
            });

            var internalServiceScheme = new OpenApiSecurityScheme
            {
                Name = InternalServiceAuthConstants.HeaderName,
                Description =
                    "Clave compartida con Middleware (appsettings InternalServiceKey). " +
                    "Opcional en Swagger si el endpoint tiene AllowAnonymous.",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "InternalService"
                }
            };
            options.AddSecurityDefinition("InternalService", internalServiceScheme);

            var securityScheme = new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Description = "Ingrese el token JWT usando el formato: Bearer {token}",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            };

            options.AddSecurityDefinition("Bearer", securityScheme);
            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                [securityScheme] = Array.Empty<string>()
            });
        });

        return services;
    }
}
