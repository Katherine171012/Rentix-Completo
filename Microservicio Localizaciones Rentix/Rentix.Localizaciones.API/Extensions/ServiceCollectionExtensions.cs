using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Rentix.Localizaciones.Business.Interfaces;
using Rentix.Localizaciones.Business.Services;
using Rentix.Localizaciones.DataAccess.Context;
using Rentix.Localizaciones.DataManagement.Interfaces;
using Rentix.Localizaciones.DataManagement.Services;

namespace Rentix.Localizaciones.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("La cadena de conexion 'DefaultConnection' no esta configurada.");

        services.AddDbContext<RentixLocalizacionesDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.CommandTimeout(120);
                npgsql.EnableRetryOnFailure(maxRetryCount: 1);
            }));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IPaisDataService, PaisDataService>();
        services.AddScoped<ICiudadDataService, CiudadDataService>();
        services.AddScoped<ILocalizacionDataService, LocalizacionDataService>();

        services.AddScoped<IPaisService, PaisService>();
        services.AddScoped<ICiudadService, CiudadService>();
        services.AddScoped<ILocalizacionService, LocalizacionService>();
        services.AddScoped<IBookingLocalizacionService, BookingLocalizacionService>();

        return services;
    }

    public static IServiceCollection AddCustomSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Rentix Localizaciones API",
                Version = "v1"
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
            options.AddSecurityRequirement(new OpenApiSecurityRequirement { [securityScheme] = Array.Empty<string>() });
        });

        return services;
    }
}
