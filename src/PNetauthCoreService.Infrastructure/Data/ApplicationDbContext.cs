using Microsoft.EntityFrameworkCore;
using PNet.Framework.Infrastructure.Data;
using PNetauthCoreService.Domain.Entities;

namespace PNetauthCoreService.Infrastructure.Data;

public class ApplicationDbContext : AppDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<ProcessItem> ProcessItems => Set<ProcessItem>();
}
