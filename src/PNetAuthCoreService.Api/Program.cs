using Microsoft.Data.SqlClient;
using PNet.Framework.Aplication.Common.Middleware;
using PNetAuthCoreService.Application.Common.Extensions;
using PNetAuthCoreService.Infrastructure.Data;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Carga de configuración por entorno
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
    .AddEnvironmentVariables();

// Logging con Serilog
builder.Host.UseSerilog((context, config) =>
    config.ReadFrom.Configuration(context.Configuration));

// Configuración de Kestrel para Docker
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(80); // HTTP
});

builder.Services.AddControllers();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddWebServices();

// HealthCheck básico
builder.Services.AddHealthChecks();

// Logger estático
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

// Validación manual de conexión a SQL Server
var connectionString = builder.Configuration.GetConnectionString("PrimaryDbConnection");

try
{
    using var connection = new SqlConnection(connectionString);
    connection.Open();
    Log.Information("✅ Conexión a SQL Server exitosa: {ConnectionString}", connectionString);
}
catch (Exception ex)
{
    Log.Error(ex, "❌ Error al conectar con SQL Server usando: {ConnectionString}", connectionString);
}

var app = builder.Build();

// Pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseHttpsRedirection();
    app.UseHsts();
}

app.UseHealthChecks("/health");
app.UseStaticFiles();
app.UseRouting();
app.UseCors("_configCors");
app.UseMiddleware<ErrorHandlerMiddleware>();
app.UseSwaggerWithVersion();
app.MapControllers();
app.UseSerilogRequestLogging();

app.Run();
