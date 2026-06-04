using Rentix.Seguridad.API.Extensions;
using Rentix.Seguridad.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddRentixApiVersioning();
builder.Services.AddRentixSwagger();
builder.Services.AddRentixJwtAuthentication(builder.Configuration);
builder.Services.AddRentixSeguridadServices(builder.Configuration);
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Rentix.Seguridad v1");
});

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
