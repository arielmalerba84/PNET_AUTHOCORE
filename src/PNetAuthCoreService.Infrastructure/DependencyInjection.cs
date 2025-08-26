using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using PNet.Framework.Aplication.Interfaces.Data;
using PNet.Framework.Aplication.Interfaces.Repositories.Base;
using PNet.Framework.Infrastructure.Data;
using PNet.Framework.Infrastructure.Repositories;
using PNetAuthCoreService.Application.Common.Interfaces;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Infrastructure.Data;
using PNetAuthCoreService.Infrastructure.Repositories;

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

        services.AddSingleton(TimeProvider.System);
        services.AddScoped<AppDbContext, ApplicationDbContext>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));

        services.AddScoped<IRolRepository, RolRepository>();
        services.AddScoped<IPerfilRepository, PerfilRepository>();
        services.AddScoped<IProcessItemRepository, ProcessItemRepository>();
        services.AddScoped<IPnetSystemRepository, PNetSystemRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserStatesRepository, UserStateRepository>();

        return services;
    }
}
