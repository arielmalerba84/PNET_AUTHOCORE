using Microsoft.EntityFrameworkCore;
using PNet.Framework.Aplication.Common.Middleware;
using PNetAuthCoreService.Application.Common.Extensions;
using PNetAuthCoreService.Infrastructure.Data;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Limits.MaxRequestHeadersTotalSize = 1048576;
});

// Para permitir que la API escuche en todas las interfaces
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(80); // HTTP
    options.ListenAnyIP(443); // HTTPS si lo necesitás
});

builder.Services.AddControllers();

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddWebServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    ////await app.InitialiseDatabaseAsync();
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
