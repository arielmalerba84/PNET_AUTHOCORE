using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PNetAuthCoreService.Domain.Entities;

namespace PNetAuthCoreService.Infrastructure.Data.Configurations
{
    public class PnetSystemConfiguration : IEntityTypeConfiguration<PnetSystem>
    {



        public void Configure(EntityTypeBuilder<PnetSystem> builder)
        {
            builder.ToTable("Systems");
            builder.HasKey(x => x.SystemId);
            builder.Property(x => x.SystemId).ValueGeneratedOnAdd();
            
            // builder.Property(t => t.SystemId).IsRequired();
           // builder.Property(x => x.Id).HasColumnName("SystemId");
            builder.Property(t => t.Name).HasMaxLength(100).IsRequired();
            builder.Property(t => t.Description).HasMaxLength(500);
            builder.Property(t => t.SystemXApiKey).HasMaxLength(256).IsRequired();
            builder.Property(t => t.SystemCode).HasMaxLength(100);
            builder.Property(t => t.CreatedAt).IsRequired();
            builder.Property(t => t.UpdateAt);
            builder.Property(t => t.IsEnabled).IsRequired();
            builder.Property(t => t.IsDeleted).IsRequired();
        }


    }
}
