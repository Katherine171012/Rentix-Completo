using Microsoft.AspNetCore.HttpOverrides;

using Microsoft.EntityFrameworkCore;

using Rentix.Clientes.API.Extensions;

using Rentix.Clientes.API.Middleware;

using Rentix.Clientes.DataAccess.Context;



var builder = WebApplication.CreateBuilder(args);



builder.Services.AddControllers();

builder.Services.AddRentixApiVersioning();

builder.Services.AddRentixSwagger();

builder.Services.AddRentixJwtAuthentication(builder.Configuration);

builder.Services.AddRentixClientesServices(builder.Configuration);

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

app.UseSwaggerUI(c =>

{

    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Rentix.Clientes v1");

});



app.UseMiddleware<ExceptionHandlingMiddleware>();



if (!app.Environment.IsDevelopment())

    app.UseHttpsRedirection();



app.UseAuthentication();

app.UseAuthorization();



app.MapGet("/health", () => Results.Ok(new { service = "Rentix.Clientes", status = "ok" }));



app.MapGet("/health/db", async (RentixClientesDbContext db, CancellationToken cancellationToken) =>

{

    try

    {

        var canConnect = await db.Database.CanConnectAsync(cancellationToken);

        return canConnect

            ? Results.Ok(new { service = "Rentix.Clientes", database = "ok" })

            : Results.Json(new { service = "Rentix.Clientes", database = "unreachable" }, statusCode: StatusCodes.Status503ServiceUnavailable);

    }

    catch (Exception ex)

    {

        return Results.Json(

            new { service = "Rentix.Clientes", database = "error", message = ex.Message },

            statusCode: StatusCodes.Status503ServiceUnavailable);

    }

});



app.MapControllers();



app.Run();



static void LogConnectionStartup(WebApplication app)

{

    var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("Clientes.Startup");

    var cs = app.Configuration.GetConnectionString("DefaultConnection");

    if (string.IsNullOrWhiteSpace(cs))

    {

        logger.LogError("ConnectionStrings:DefaultConnection vacía. Revise appsettings.Production.json");

        return;

    }



    if (cs.Contains("CAMBIAR_PASSWORD", StringComparison.OrdinalIgnoreCase))

        logger.LogError("DefaultConnection aún tiene placeholder CAMBIAR_PASSWORD — la BD no conectará.");



    try

    {

        var csb = new Npgsql.NpgsqlConnectionStringBuilder(cs);

        logger.LogInformation(

            "BD Clientes: Host={Host} Port={Port} Database={Database} Pooling={Pooling} MaxPool={MaxPool}",

            csb.Host,

            csb.Port,

            csb.Database,

            csb.Pooling,

            csb.MaxPoolSize);

    }

    catch

    {

        logger.LogWarning("No se pudo parsear DefaultConnection para log de diagnóstico.");

    }

}


