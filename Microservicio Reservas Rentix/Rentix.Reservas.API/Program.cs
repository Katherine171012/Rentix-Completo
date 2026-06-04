using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Rentix.Reservas.API.Configuration;
using Rentix.Reservas.API.Extensions;
using Rentix.Reservas.API.Grpc;
using Rentix.Reservas.API.Middleware;
using Rentix.Reservas.DataAccess.Context;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(KestrelEndpointConfiguration.ConfigureEndpoints);

if (!builder.Environment.IsDevelopment())
{
    builder.Services.Configure<ForwardedHeadersOptions>(options =>
    {
        options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
        options.KnownNetworks.Clear();
        options.KnownProxies.Clear();
    });
}

builder.Services.AddGrpc(options =>
{
    options.EnableDetailedErrors = builder.Environment.IsDevelopment();
});
builder.Services.AddControllers();
builder.Services.AddRentixApiVersioning();
builder.Services.AddRentixSwagger();
builder.Services.AddRentixJwtAuthentication(builder.Configuration);
builder.Services.AddRentixReservasServices(builder.Configuration);
builder.Services.AddAuthorization();

var app = builder.Build();

app.Services.LogBookingIntegrationsConfiguration();
LogKestrelEndpoints(app);
LogConnectionStartup(app);

if (!app.Environment.IsDevelopment())
    app.UseForwardedHeaders();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Rentix Reservas v1");
});

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { service = "Rentix.Reservas", status = "ok" }));

app.MapGet("/health/db", async (RentixReservasDbContext db, CancellationToken cancellationToken) =>
{
    try
    {
        var canConnect = await db.Database.CanConnectAsync(cancellationToken);
        return canConnect
            ? Results.Ok(new { service = "Rentix.Reservas", database = "ok" })
            : Results.Json(new { service = "Rentix.Reservas", database = "unreachable" }, statusCode: StatusCodes.Status503ServiceUnavailable);
    }
    catch (Exception ex)
    {
        return Results.Json(
            new { service = "Rentix.Reservas", database = "error", message = ex.Message },
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }
});

app.MapControllers();
app.MapGrpcService<ReservasGrpcService>();
app.MapGrpcService<ReservasInternoGrpcService>();

app.Run();

static void LogConnectionStartup(WebApplication app)
{
    var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("Reservas.Startup");
    var cs = app.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrWhiteSpace(cs))
    {
        logger.LogError("ConnectionStrings:DefaultConnection vacía.");
        return;
    }

    try
    {
        var csb = new Npgsql.NpgsqlConnectionStringBuilder(cs);
        logger.LogInformation(
            "BD Reservas: Host={Host} Port={Port} Database={Database} MaxPool={MaxPool}",
            csb.Host,
            csb.Port,
            csb.Database,
            csb.MaxPoolSize);
    }
    catch
    {
        logger.LogWarning("No se pudo parsear DefaultConnection.");
    }
}

static void LogKestrelEndpoints(WebApplication app)
{
    var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("Kestrel.Startup");

    if (app.Environment.IsDevelopment())
    {
        logger.LogInformation(
            "Kestrel Development: REST http://localhost:{RestPort} (HTTP/1), gRPC h2c http://localhost:{GrpcPort} (HTTP/2)",
            KestrelEndpointConfiguration.DevelopmentRestPort,
            KestrelEndpointConfiguration.DevelopmentGrpcPort);
        return;
    }

    logger.LogInformation(
        "Kestrel Production: endpoint por defecto (PORT/ASPNETCORE_URLS, típ. {Port}) con Http1AndHttp2 para REST + gRPC",
        KestrelEndpointConfiguration.ResolveProductionPort());
}
