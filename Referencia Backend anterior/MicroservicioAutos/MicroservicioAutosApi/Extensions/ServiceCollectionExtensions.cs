using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MicroservicioAutosApi.Auditing;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosBusiness.Models.Settings;
using MicroservicioAutosBusiness.Services;
using MicroservicioAutosDataAccess.Auditing;
using MicroservicioAutosDataAccess.Context;
using MicroservicioAutosDataAccess.Interceptors;
using MicroservicioAutosDataManagement.Interfaces;
using MicroservicioAutosDataManagement.Services;

namespace MicroservicioAutosApi.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("La cadena de conexion 'DefaultConnection' no esta configurada.");

            services.AddScoped<AuditoriaEjecucionContext>();
            services.AddScoped<IAuditoriaEjecucionContext>(sp => sp.GetRequiredService<AuditoriaEjecucionContext>());
            services.AddScoped<AuditoriaSaveChangesInterceptor>();

            services.AddDbContext<MicroservicioAutosDbContext>((sp, options) =>
            {
                options.UseSqlServer(connectionString);
                options.AddInterceptors(sp.GetRequiredService<AuditoriaSaveChangesInterceptor>());
            });

            services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));
            services.Configure<CommerceReservaSettings>(configuration.GetSection("CommerceReserva"));

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IPasswordHasherService, PasswordHasherService>();
            services.AddScoped<IClienteService, ClienteService>();
            services.AddScoped<IVehiculoService, VehiculoService>();
            services.AddScoped<IReservaService, ReservaService>();
            services.AddScoped<IFacturaService, FacturaService>();
            services.AddScoped<ILocalizacionService, LocalizacionService>();
            services.AddScoped<IConductorService, ConductorService>();
            services.AddScoped<IExtraService, ExtraService>();
            services.AddScoped<ICategoriaVehiculoService, CategoriaVehiculoService>();
            services.AddScoped<IPaisService, PaisService>();
            services.AddScoped<ICiudadService, CiudadService>();
            services.AddScoped<IMarcaVehiculoService, MarcaVehiculoService>();
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<IRolService, RolService>();
            services.AddScoped<IUsuarioRolService, UsuarioRolService>();
            services.AddScoped<IAuditoriaService, AuditoriaService>();
            services.AddScoped<IReservaExtraService, ReservaExtraService>();
            services.AddScoped<IReservaConductorService, ReservaConductorService>();

            services.AddScoped<IAuditoriaDataService, AuditoriaDataService>();
            services.AddScoped<ICategoriaVehiculoDataService, CategoriaVehiculoDataService>();
            services.AddScoped<ICiudadDataService, CiudadDataService>();
            services.AddScoped<IClienteDataService, ClienteDataService>();
            services.AddScoped<IConductorDataService, ConductorDataService>();
            services.AddScoped<IExtraDataService, ExtraDataService>();
            services.AddScoped<IFacturaDataService, FacturaDataService>();
            services.AddScoped<ILocalizacionDataService, LocalizacionDataService>();
            services.AddScoped<IMarcaVehiculoDataService, MarcaVehiculoDataService>();
            services.AddScoped<IPaisDataService, PaisDataService>();
            services.AddScoped<IReservaConductorDataService, ReservaConductorDataService>();
            services.AddScoped<IReservaDataService, ReservaDataService>();
            services.AddScoped<IReservaExtraDataService, ReservaExtraDataService>();
            services.AddScoped<IRolDataService, RolDataService>();
            services.AddScoped<IUsuarioDataService, UsuarioDataService>();
            services.AddScoped<IUsuarioRolDataService, UsuarioRolDataService>();
            services.AddScoped<IVehiculoDataService, VehiculoDataService>();

            return services;
        }
    }
}
