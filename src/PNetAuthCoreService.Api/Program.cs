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


builder.Services.AddControllers();

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddWebServices(builder.Configuration);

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
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.UseSerilogRequestLogging();

app.Run();
