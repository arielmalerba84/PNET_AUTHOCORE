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
    
<<<<<<< HEAD
=======
   public DbSet<PnetSystem> PnetSystems => Set<PnetSystem>();
>>>>>>> develop
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Perfil> Perfiles => Set<Perfil>();

    public DbSet<PerfilRol> PerfilRoles => Set<PerfilRol>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new PerfilConfiguration());
        modelBuilder.ApplyConfiguration(new RolConfiguration());
        modelBuilder.ApplyConfiguration(new PerfilRolConfiguration());

        base.OnModelCreating(modelBuilder);
    }
}


