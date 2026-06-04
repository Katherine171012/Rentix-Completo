using Rentix.Catalogo.API.Extensions;
using Rentix.Catalogo.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddRentixApiVersioning();
builder.Services.AddRentixSwagger();
builder.Services.AddRentixJwtAuthentication(builder.Configuration);
builder.Services.AddRentixCatalogoServices(builder.Configuration);
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Rentix Catálogo v1");
});

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
