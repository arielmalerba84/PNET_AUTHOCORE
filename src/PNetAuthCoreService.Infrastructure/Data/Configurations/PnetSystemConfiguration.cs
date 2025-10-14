using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PNetAuthCoreService.Domain.Entities;

namespace PNetAuthCoreService.Infrastructure.Data.Configurations
{
    public class PNetSystemConfiguration : IEntityTypeConfiguration<PNetSystem>
    {



        public void Configure(EntityTypeBuilder<PNetSystem> builder)
        {
            builder.ToTable("PNetSystems");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(t => t.Name).HasMaxLength(100).IsUnicode(false).IsRequired();
            builder.Property(t => t.Description).HasMaxLength(500).IsUnicode(false);
            builder.Property(t => t.SystemXApiKey).HasMaxLength(256).IsUnicode(false).IsRequired();
            builder.Property(t => t.RegistrationXApiKey).HasMaxLength(256).IsUnicode(false).IsRequired();          
            builder.Property(t => t.SystemCode).HasMaxLength(10).IsUnicode(false).IsRequired();
            builder.Property(t => t.CreatedAt).IsRequired();
            builder.Property(t => t.UpdateAt);
            builder.Property(t => t.IsEnabled).IsRequired();
            builder.Property(t => t.IsDeleted).IsRequired();
        }


    }
}
