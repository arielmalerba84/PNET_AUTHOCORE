using Microsoft.EntityFrameworkCore;
using PNet.Framework.Aplication.Common.Middleware;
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
// Kestrel: escucha en todas las interfaces PARA DOCKER COMENTAR LOCAL ANYIP(80) PARA CORRER LOCAL
// ------------------------
//builder.WebHost.ConfigureKestrel(opt => opt.ListenAnyIP(80));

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

app.UseRouting();
app.UseCors("_configCors");
app.UseMiddleware<ErrorHandlerMiddleware>();

// ------------------------
// Swagger
// ------------------------
app.UseSwagger();

//DOCKER
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "AuthCore API V1");
    c.RoutePrefix = string.Empty; // para acceder desde http://localhost:9000/
});

// LOCALhttps://localhost:5001/
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "AuthCore API V1");
    c.RoutePrefix = "swagger"; 
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.UseSerilogRequestLogging();

// ------------------------
// Run
// ------------------------
app.Run();
