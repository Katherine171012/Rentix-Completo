using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;

namespace Middleware.Rentix.Interno.Api.Extensions;

public static class SwaggerExtensions
{
    private const string InternoRoutePrefix = "api/v1";

    /// <summary>Orden en Swagger: un bloque por microservicio.</summary>
    private static readonly string[] TagOrder =
    [
        "Autenticación",
        "Usuarios",
        "Roles",
        "Roles de Usuario",
        "Auditoría",
        "Vehículos",
        "Categorías de Vehículo",
        "Marcas de Vehículo",
        "Extras",
        "Localizaciones",
        "Ciudades",
        "Países",
        "Clientes",
        "Conductores",
        "Reservas",
        "Conductores de Reserva",
        "Extras de Reserva",
        "Facturas"
    ];

    public static IServiceCollection AddRentixInternoSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Rentix Middleware Interno — API V1",
                Version = "v1",
                Description =
                    "Proxy hacia microservicios Rentix (mismas rutas y JSON que cada MS). " +
                    "Catálogo, Localizaciones, Clientes y Reservas: el middleware envía X-Internal-Service-Key automáticamente. " +
                    "Seguridad /interno/*: requiere JWT (Authorize → Bearer tras login). " +
                    "Auth: POST /api/v1/auth/login."
            });

            options.DocInclusionPredicate((_, apiDesc) =>
                apiDesc.RelativePath?.StartsWith(InternoRoutePrefix, StringComparison.OrdinalIgnoreCase) == true);

            options.TagActionsBy(api =>
            {
                var tag = api.ActionDescriptor.EndpointMetadata
                    .OfType<TagsAttribute>()
                    .SelectMany(t => t.Tags)
                    .FirstOrDefault();

                if (!string.IsNullOrEmpty(tag))
                    return new[] { tag };

                return new[] { "Interno" };
            });

            options.OrderActionsBy(api =>
            {
                var tag = api.ActionDescriptor.EndpointMetadata
                    .OfType<TagsAttribute>()
                    .SelectMany(t => t.Tags)
                    .FirstOrDefault() ?? "Interno";

                var tagIndex = Array.IndexOf(TagOrder, tag);
                if (tagIndex < 0)
                    tagIndex = TagOrder.Length;

                return $"{tagIndex:D2}_{api.RelativePath}_{api.HttpMethod}";
            });

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "JWT de POST /api/v1/auth/login. Solo obligatorio en Seguridad /interno/*."
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                    },
                    Array.Empty<string>()
                }
            });
        });

        return services;
    }
}
