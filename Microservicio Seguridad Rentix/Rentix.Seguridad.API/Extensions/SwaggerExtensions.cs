using Microsoft.OpenApi.Models;
using Rentix.Seguridad.API.Authentication;

namespace Rentix.Seguridad.API.Extensions;

public static class SwaggerExtensions
{
    public static IServiceCollection AddRentixSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Rentix.Seguridad API",
                Version = "v1",
                Description =
                    "Endpoints interno: el middleware envía el header " +
                    InternalServiceAuthConstants.HeaderName +
                    " (mismo valor que InternalServiceKey en configuración)."
            });

            options.AddSecurityDefinition("InternalService", new OpenApiSecurityScheme
            {
                Name = InternalServiceAuthConstants.HeaderName,
                Description = "Clave compartida con Middleware (appsettings InternalServiceKey).",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey
            });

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
