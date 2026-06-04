using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Rentix.Localizaciones.API.Authentication;
using Rentix.Localizaciones.Business.Models.Settings;

namespace Rentix.Localizaciones.API.Extensions;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddCustomAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtSection = configuration.GetSection("JwtSettings");
        var jwtSettings = jwtSection.Get<JwtSettings>() ?? new JwtSettings();

        services.Configure<JwtSettings>(jwtSection);

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = InternalServiceAuthConstants.CompositeScheme;
                options.DefaultChallengeScheme = InternalServiceAuthConstants.CompositeScheme;
            })
            .AddPolicyScheme(InternalServiceAuthConstants.CompositeScheme, "JWT o servicio interno", options =>
            {
                options.ForwardDefaultSelector = context =>
                    MiddlewareConsumedRoutes.IsMatch(context.Request.Path)
                        ? InternalServiceAuthConstants.SchemeName
                        : JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtSettings.Audience,
                    ValidateLifetime = true,
                    NameClaimType = ClaimTypes.Name,
                    RoleClaimType = ClaimTypes.Role,
                    ClockSkew = TimeSpan.Zero
                };
            })
            .AddScheme<AuthenticationSchemeOptions, InternalServiceAuthenticationHandler>(
                InternalServiceAuthConstants.SchemeName,
                null);

        return services;
    }
}
