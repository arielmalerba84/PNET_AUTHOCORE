using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Win32;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNet.Framework.Aplication.Interfaces.Repositories.Base;
using PNet.Framework.Aplication.Interfaces.RestApi;
using PNet.Framework.Infrastructure.Data;
using PNet.Framework.Infrastructure.Repositories;
using PNet.Framework.Infrastructure.RestApi;
using PNetAuthCoreService.Application.Common.Interfaces;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Users.Commands.CreateUser;
using PNetAuthCoreService.Application.Users.Dto.Response;
using PNetAuthCoreService.Infrastructure.Data;
using PNetAuthCoreService.Infrastructure.Data.Configurations;
using PNetAuthCoreService.Infrastructure.Data.Configurations.Settings;
using PNetAuthCoreService.Infrastructure.Repositories;
using PNetAuthCoreService.Infrastructure.Services;
using RestSharp;

namespace Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("PrimaryDbConnection");
        var commandTimeout = configuration.GetValue<int>("CommandTimeout");

        Guard.Against.Null(connectionString, message: "Connection string 'PrimaryDbConnection' not found.");

        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());

            options.UseSqlServer(connectionString,
                 sqlServerOptions => sqlServerOptions.CommandTimeout(commandTimeout))
            .EnableDetailedErrors(true)
            .EnableSensitiveDataLogging(true);
        });

        ////services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();
        ////services.AddScoped<ISaveChangesInterceptor, DispatchDomainEventsInterceptor>();

        // Base framework 
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<AppDbContext, ApplicationDbContext>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));

        // Repositories
        services.AddScoped<IProcessItemRepository, ProcessItemRepository>();
        services.AddScoped<IPNetSystemRepository, PNetSystemRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
         services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRolRepository, RolRepository>();
        services.AddScoped<IPerfilRepository, PerfilRepository>();
        services.AddScoped<IProfileRoleRepository, ProfileRoleRepository>();
        services.AddScoped<IUserStatesRepository, UserStateRepository>();
        services.AddScoped<IUserPNetSystemRepository, UserPNetSystemRepository>();
        services.AddScoped<IUserPermissionService, UserPermissionService>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IUserPNetSystemProfileRepository, UserPNetSystemProfileRepository>();


        // Secman & HTTP client REST

        // Settings
        services.Configure<SecmanSettings>(
            configuration.GetSection("Secman"));

        //REGISTRO NECESARIO PARA RESOLVER EL ERROR
        services.AddScoped<IRestClient>(provider =>
        {
            var configuration = provider.GetRequiredService<IConfiguration>();
            var baseUrl = configuration["Secman:BaseUrl"]; 
            var options = new RestClientOptions(baseUrl ?? "")
            {
                ThrowOnAnyError = false
            };
            return new RestClient(options);
        });

        services.AddScoped<IClientRestApi, ClientRestApi>();
        services.AddScoped<ISecmanApiClient,SecmanApiClient>();
        services.AddScoped<IRegistrationService, RegistrationService>();
        services.AddScoped<IRegistrationHelperService, RegistrationHelperService>();
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<IApiKeyService, ApiKeyService>();
        //services.AddScoped<IRequestHandler<CreateInternalUserCommand, ResultResponse<CreateUserResponseDto>>,
        //        CreateInternalUserCommandHandler>();
        //services.AddScoped<IRequestHandler<CreateExternalUserCommand, ResultResponse<CreateUserResponseDto>>,
        //      CreateExternalUserCommandHandler>();



        return services;
    }
}
