using Middleware.Rentix.Interno.Api.Extensions;
using Middleware.Rentix.Interno.Api.Middleware;
using Middleware.Rentix.Interno.Business.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddCors(options => {
    options.AddPolicy("AllowFrontend", policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});
builder.Services.AddRentixInternoSwagger();
builder.Services.AddMiddlewareRentixInternoBusiness(builder.Configuration);
builder.Services.AddRentixInternoGrpcClients(builder.Configuration);

var app = builder.Build();

app.Services.LogRentixInternoServicesConfiguration();
app.Services.LogRentixInternoGrpcConfiguration();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Rentix Middleware Interno — V1");
});

app.Use(async (context, next) =>
{
    context.Request.EnableBuffering();
    await next();
});

app.UseCors("AllowFrontend");
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();
