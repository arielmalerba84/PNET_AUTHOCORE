using Microsoft.EntityFrameworkCore;
using PNet.Framework.Infrastructure.Data;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Infrastructure.Data.Configurations;

namespace PNetAuthCoreService.Infrastructure.Data;

public class ApplicationDbContext : AppDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<PnetSystem> Systems => Set<PnetSystem>();
    public DbSet<ProcessItem> ProcessItems => Set<ProcessItem>();
    
   public DbSet<PnetSystem> PnetSystems => Set<PnetSystem>();
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Perfil> Perfiles => Set<Perfil>();

    public DbSet<User> Users => Set<User>();
    public DbSet<UserState> UserStates => Set<UserState>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new PerfilConfiguration());
        modelBuilder.ApplyConfiguration(new RolConfiguration());
        modelBuilder.ApplyConfiguration(new PerfilRolConfiguration());
        modelBuilder.ApplyConfiguration(new AuditLogConfiguration());
        modelBuilder.ApplyConfiguration(new PnetSystemConfiguration());
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new UserPNetSystemConfiguration());
        modelBuilder.ApplyConfiguration(new UserPNetSystemProfileConfiguration());
        modelBuilder.ApplyConfiguration(new UserStateConfiguration());
        modelBuilder.ApplyConfiguration(new UserStatusHistoryConfiguration());

        base.OnModelCreating(modelBuilder);
    }
}
