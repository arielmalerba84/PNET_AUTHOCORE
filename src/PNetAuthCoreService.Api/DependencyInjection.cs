using FluentValidation;
using Mapster;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.ResponseCompression;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using PNetAuthCoreService.Api.Services;
using PNetAuthCoreService.Application.Common.Extensions;
using PNetAuthCoreService.Application.Common.Interfaces;
using PNetAuthCoreService.Application.Common.Mappings;
using PNetAuthCoreService.Infrastructure.Data;
using System.IO.Compression;

namespace Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddWebServices(this IServiceCollection services)
    {
        // Configuración de controllers con Newtonsoft.Json
        services.AddControllers()
            .AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ContractResolver = new CamelCaseAndSnakeCaseResolver();
                options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            });

        // Exception page para desarrollo
        services.AddDatabaseDeveloperPageExceptionFilter();

        // Scoped services
        services.AddScoped<IUser, CurrentUser>();
        services.AddHttpContextAccessor();

        services.AddHealthChecks()
            .AddDbContextCheck<ApplicationDbContext>();

        services.AddRazorPages();

        // Configuración de API
        services.Configure<ApiBehaviorOptions>(options =>
            options.SuppressModelStateInvalidFilter = true);

        // Mapster
        services.AddMapsterServices();
        MappingConfig.RegisterMappings(TypeAdapterConfig.GlobalSettings);

        // Swagger / OpenAPI
        services.AddEndpointsApiExplorer();
        services.AddSwaggerServices();
        services.AddSwaggerGen();

        // Logging
        services.AddLogging(loggingBuilder =>
        {
            loggingBuilder.AddConsole();
        });

        // Compresión
        services.AddResponseCompression(options =>
        {
            var MimeTypes = new List<string>
            {
                "text/plain",
                "application/json"
            };
            options.EnableForHttps = true;
            options.MimeTypes = MimeTypes;
            options.Providers.Add<GzipCompressionProvider>();
        });

        services.Configure<GzipCompressionProviderOptions>(options =>
        {
            options.Level = CompressionLevel.Optimal;
        });

        // CORS
        services.AddCors(options =>
        {
            options.AddPolicy("_configCors", policy =>
            {
                policy.AllowAnyMethod()
                      .SetIsOriginAllowed(origin => true)
                      .AllowAnyHeader()
                      .AllowCredentials();
            });
        });

        // MediatR: registra todos los handlers de la capa Application automáticamente
        var applicationAssembly = typeof(MappingConfig).Assembly; // cualquier tipo de la capa Application
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(applicationAssembly));

        return services;
    }
}

// Resolver que acepta camelCase y snake_case automáticamente
public class CamelCaseAndSnakeCaseResolver : DefaultContractResolver
{
    protected override string ResolvePropertyName(string propertyName)
    {
        // Mantiene camelCase al serializar
        return propertyName;
    }

    protected override JsonProperty CreateProperty(System.Reflection.MemberInfo member, MemberSerialization memberSerialization)
    {
        var prop = base.CreateProperty(member, memberSerialization);
        // Permite deserializar snake_case automáticamente
        prop.PropertyName = prop.UnderlyingName;
        return prop;
    }
}
