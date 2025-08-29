using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.ResponseCompression;
using PNetAuthCoreService.Application.Common.Extensions;
using PNetAuthCoreService.Application.Common.Interfaces;
using PNetAuthCoreService.Infrastructure.Data;
using PNetAuthCoreService.Api.Services;
using System.IO.Compression;

namespace Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddWebServices(this IServiceCollection services)
    {
        //AGREGADO DE SNAKE CASE PARA QUE SERIALICE CORRECTAMENTE LA PROPIEDAD DE LA DATA QUE VENGA CON FORMATO GUION BAJO: --> {"count_special_character": 2 }
        services.AddControllers()
            .AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ContractResolver = new Newtonsoft.Json.Serialization.DefaultContractResolver
                {
                    NamingStrategy = new Newtonsoft.Json.Serialization.SnakeCaseNamingStrategy()
                };
            });


        services.AddDatabaseDeveloperPageExceptionFilter();

        services.AddScoped<IUser, CurrentUser>();

        services.AddHttpContextAccessor();

        services.AddHealthChecks()
            .AddDbContextCheck<ApplicationDbContext>();

        services.AddRazorPages();

        // Customise default API behaviour
        services.Configure<ApiBehaviorOptions>(options =>
            options.SuppressModelStateInvalidFilter = true);

        services.AddMapsterServices();

        services.AddEndpointsApiExplorer();

        services.AddSwaggerServices();
        services.AddSwaggerGen();

        services.AddLogging(loggingBuilder =>
        {
            loggingBuilder.AddConsole(); 
        });



        // Configura el LanguageManager global
        ////ValidatorOptions.Global.LanguageManager = new CustomSpanishLanguageManager();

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

        services.AddCors(options =>
        {
            options.AddPolicy("_configCors",
                policy
                        =>
                {
                    policy.AllowAnyMethod()
                    .SetIsOriginAllowed(origin => true)
                            .AllowAnyHeader()
                            .AllowCredentials();
                });
        });

        return services;
    }


}
