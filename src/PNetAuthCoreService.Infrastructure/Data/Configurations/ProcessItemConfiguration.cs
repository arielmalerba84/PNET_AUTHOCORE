using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PNetAuthCoreService.Domain.Entities;

namespace PNetAuthCoreService.Infrastructure.Data.Configurations;

public class ProcessItemConfiguration : IEntityTypeConfiguration<ProcessItem>
{
    public void Configure(EntityTypeBuilder<ProcessItem> builder)
    {
        builder.Property(t => t.Origin).HasMaxLength(200).IsRequired();
        builder.Property(t => t.ProcessDescription).HasMaxLength(200).IsRequired();
        builder.HasKey(t => t.Id);
    }
}
