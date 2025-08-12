using Microsoft.EntityFrameworkCore;
using PNet.Framework.Infrastructure.Data;
using PNetAuthCoreService.Domain.Entities;

namespace PNetAuthCoreService.Infrastructure.Data;

public class ApplicationDbContext : AppDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<ProcessItem> ProcessItems => Set<ProcessItem>();
    
   public DbSet<PnetSystem> Systems => Set<PnetSystem>();
}
