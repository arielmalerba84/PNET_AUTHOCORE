using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using PNet.Framework.Domain.Common;
using PNet.Framework.Infrastructure.Data;
using PNetAuthCoreService.Application.Common.Audit;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Infrastructure.Data.Configurations;
using System.Text.Json;

namespace PNetAuthCoreService.Infrastructure.Data
{
    public class ApplicationDbContext : AppDbContext
    {
        private readonly string _currentUser;
        private readonly Guid _transactionId = Guid.NewGuid();

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IHttpContextAccessor accessor)
            : base(options)
        {
            _currentUser = accessor.HttpContext?.User?.Identity?.Name ?? "System";
        }

        public DbSet<ProcessItem> ProcessItems => Set<ProcessItem>();
        public DbSet<PNetSystem> PNetSystems => Set<PNetSystem>();
        public DbSet<Rol> Roles => Set<Rol>();
        public DbSet<Perfil> Perfiles => Set<Perfil>();
        public DbSet<User> Users => Set<User>();
        public DbSet<UserState> UserStates => Set<UserState>();
        public DbSet<PerfilRol> PerfilRoles => Set<PerfilRol>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
        public DbSet<UserPNetSystem> UsersPNetSystems => Set<UserPNetSystem>();
        public DbSet<UserPNetSystemProfile> UsersPNetSystemProfiles => Set<UserPNetSystemProfile>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new PerfilConfiguration());
        modelBuilder.ApplyConfiguration(new RolConfiguration());
        modelBuilder.ApplyConfiguration(new PerfilRolConfiguration());
        modelBuilder.ApplyConfiguration(new AuditLogConfiguration());
        modelBuilder.ApplyConfiguration(new PNetSystemConfiguration());
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new UserPNetSystemConfiguration());
        modelBuilder.ApplyConfiguration(new UserPNetSystemProfileConfiguration());
        modelBuilder.ApplyConfiguration(new UserStateConfiguration());
        modelBuilder.ApplyConfiguration(new UserStatusHistoryConfiguration());

            base.OnModelCreating(modelBuilder);
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ChangeTracker.DetectChanges();

            // Captura de auditoría antes de guardar
            var auditEntries = OnBeforeSaveChanges();

            // Guardamos las entidades principales primero
            var result = await base.SaveChangesAsync(cancellationToken);

            // Actualizamos RecordId de las auditorías para entidades Added
            foreach (var audit in auditEntries.Where(a => a.Operation == "Added"))
            {
                var entry = ChangeTracker.Entries()
                    .FirstOrDefault(e => e.Entity.GetType().Name == audit.Code &&
                                         e.State != EntityState.Detached);

                if (entry != null)
                {
                    var pk = entry.Properties.First(p => p.Metadata.IsPrimaryKey());
                    audit.RecordId = Convert.ToInt32(pk.CurrentValue); // EF Core ya asignó el Id correcto
                }
            }

            // Guardamos las auditorías
            if (auditEntries.Any())
            {
                AuditLogs.AddRange(auditEntries);
                await base.SaveChangesAsync(cancellationToken);
            }

            return result;
        }

        private List<AuditLog> OnBeforeSaveChanges()
        {
            var auditEntries = new List<AuditLog>();

            foreach (var entry in ChangeTracker.Entries())
            {
                var entityType = entry.Entity.GetType();

                if (!Attribute.IsDefined(entityType, typeof(AuditableAttribute)))
                    continue;

                if (entry.Entity is AuditLog || entry.State == EntityState.Detached || entry.State == EntityState.Unchanged)
                    continue;


                var tableName = entry.Metadata.GetTableName()!;
                var auditCode = AuditCodes.GetCode(tableName);

                var audit = new AuditLog
                {
                    TableName = entry.Metadata.GetTableName()!,
                    UserName = _currentUser,
                    Operation = entry.State.ToString(),
                    OperationDate = DateTime.UtcNow,
                    TransactionID = _transactionId,
                    Code = AuditCodes.GetCode(tableName)!//entityType.Name
                };

                //Asignar RecordId siempre, para Added/Modified/Deleted
                var pk = entry.Properties.First(p => p.Metadata.IsPrimaryKey());
                  audit.RecordId = Convert.ToInt32(pk.CurrentValue ?? pk.OriginalValue);

                // Para entidades Added, no usar el ID temporal
                //if (entry.State == EntityState.Added)
                //{
                //    // En lugar de usar el ID temporal, marcar para procesar después del save
                //    audit.RecordId = 0; // O usar un valor placeholder
                //                        // Guardaremos el ID real en un paso posterior
                //}
                //else
                //{
                //    // Para Modified y Deleted, el ID ya es real
                //    audit.RecordId = (int)(pk.CurrentValue ?? pk.OriginalValue ?? 0);
                //}



                switch (entry.State)
                {
                    case EntityState.Added:
                        audit.NewValues = JsonSerializer.Serialize(
                            entry.Properties.ToDictionary(p => p.Metadata.Name, p => p.CurrentValue));
                        break;

                    case EntityState.Deleted:
                        audit.OldValues = JsonSerializer.Serialize(
                            entry.Properties.ToDictionary(p => p.Metadata.Name, p => p.OriginalValue));
                        break;

                    case EntityState.Modified:
                        var oldValues = new Dictionary<string, object?>();
                        var newValues = new Dictionary<string, object?>();

                        foreach (var property in entry.Properties.Where(p => p.IsModified))
                        {
                            oldValues[property.Metadata.Name] = property.OriginalValue;
                            newValues[property.Metadata.Name] = property.CurrentValue;
                        }

                        audit.OldValues = JsonSerializer.Serialize(oldValues);
                        audit.NewValues = JsonSerializer.Serialize(newValues);
                        break;
                }

                auditEntries.Add(audit);
            }

            return auditEntries;
        }

    }
}
