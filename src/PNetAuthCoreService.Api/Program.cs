using Microsoft.EntityFrameworkCore;
using PNet.Framework.Aplication.Common.Middleware;
using PNetAuthCoreService.Api.Middleware;
using PNetAuthCoreService.Application.Common.Extensions;
using PNetAuthCoreService.Infrastructure.Data;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// ------------------------
// Serilog
// ------------------------
builder.Host.UseSerilog((context, config) =>
    config.ReadFrom.Configuration(context.Configuration));

// ------------------------
// Configuración Kestrel para Docker o Local
// ------------------------
if (Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true")
{
    // Dentro de Docker escuchamo
    builder.WebHost.ConfigureKestrel(options =>
    {
        options.ListenAnyIP(80); // HTTP

    });
}

// ------------------------
// Configuración appsettings y variables de entorno
// ------------------------
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
    .AddEnvironmentVariables();

// ------------------------
// Servicios
// ------------------------
builder.Services.AddControllers();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration); // DB, repositorios
builder.Services.AddWebServices(builder.Configuration); // JWT, Swagger, CORS, etc.

// ------------------------
// Build app
// ------------------------
var app = builder.Build();

// ------------------------
// Middleware / pipeline
// ------------------------
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseHttpsRedirection();
    app.UseHsts();
}

// ------------------------
// Pipeline
// ------------------------
app.UseRouting();
app.UseCors("_configCors");
app.UseMiddleware<ErrorHandlerMiddleware>();
app.UseMiddleware<UserMiddleware>();
// ------------------------
// Swagger
// ------------------------
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "AuthCore API V1");

    if (Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true")
    {
        // Docker: accesible desde http://localhost:9000
        c.RoutePrefix = string.Empty;
    }
    else
    {
        // Local: accesible desde http://localhost:5000/swagger
        c.RoutePrefix = "swagger";
    }
});

// ------------------------
// Autenticación y autorización
// ------------------------
app.UseAuthentication();
app.UseAuthorization();

// ------------------------
// Controllers y Logging
// ------------------------
app.MapControllers();
app.UseSerilogRequestLogging();

// ------------------------
// Run
// ------------------------
app.Run();
