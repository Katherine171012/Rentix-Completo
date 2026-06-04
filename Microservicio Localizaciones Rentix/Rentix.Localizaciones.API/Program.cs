using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Rentix.Localizaciones.API.Extensions;
using Rentix.Localizaciones.API.Middleware;
using Rentix.Localizaciones.DataAccess.Context;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddCustomApiVersioning();
builder.Services.AddCustomSwagger();
builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddCustomAuthentication(builder.Configuration);
builder.Services.AddAuthorization();

var app = builder.Build();

LogConnectionStartup(app);

if (!app.Environment.IsDevelopment())
{
    app.UseForwardedHeaders(new ForwardedHeadersOptions
    {
        ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
    });
}

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Rentix Localizaciones v1");
});

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { service = "Rentix.Localizaciones", status = "ok" }));

app.MapGet("/health/db", async (RentixLocalizacionesDbContext db, CancellationToken cancellationToken) =>
{
    try
    {
        var canConnect = await db.Database.CanConnectAsync(cancellationToken);
        return canConnect
            ? Results.Ok(new { service = "Rentix.Localizaciones", database = "ok" })
            : Results.Json(new { service = "Rentix.Localizaciones", database = "unreachable" }, statusCode: StatusCodes.Status503ServiceUnavailable);
    }
    catch (Exception ex)
    {
        return Results.Json(
            new { service = "Rentix.Localizaciones", database = "error", message = ex.Message },
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }
});

app.MapControllers();

app.Run();

static void LogConnectionStartup(WebApplication app)
{
    var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("Localizaciones.Startup");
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
            "BD Localizaciones: Host={Host} Port={Port} Database={Database} MaxPool={MaxPool}",
            csb.Host,
            csb.Port,
            csb.Database,
            csb.MaxPoolSize);
    }
    catch
    {
        logger.LogWarning("No se pudo parsear DefaultConnection para log de diagnóstico.");
    }
}
