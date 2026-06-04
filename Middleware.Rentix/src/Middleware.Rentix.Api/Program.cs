using Middleware.Rentix.Api.Extensions;
using Middleware.Rentix.Api.Middleware;
using Middleware.Rentix.Business.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddRentixMiddlewareSwagger();
builder.Services.AddMiddlewareRentixBusiness(builder.Configuration);
builder.Services.AddRentixGrpcClients(builder.Configuration);
var app = builder.Build();

app.Services.LogRentixServicesConfiguration();
app.Services.LogRentixGrpcConfiguration();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Rentix Middleware — Booking V2");
});

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();
