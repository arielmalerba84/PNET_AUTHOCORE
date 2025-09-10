using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PNetAuthCoreService.Domain.Entities;

namespace PNetAuthCoreService.Infrastructure.Data.Configurations
{
    public class PerfilConfiguration : IEntityTypeConfiguration<Perfil>
    {
        public void Configure(EntityTypeBuilder<Perfil> builder)
        {
            builder.ToTable("Profiles");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name).HasMaxLength(100).IsUnicode(false).IsRequired();
            builder.Property(p => p.Description).HasMaxLength(500).IsUnicode(false);
            builder.Property(p => p.DateFrom).IsRequired();
            builder.Property(p => p.DateTo).IsRequired(false);
            builder.Property(p => p.PNetSystemId).IsRequired();
            builder.Property(p => p.CreatedAt).IsRequired();
            builder.Property(p => p.UpdateAt).IsRequired(false);
            builder.Property(p => p.IsDeleted).IsRequired();

            builder.HasOne(p => p.PNetSystem)
                   .WithMany(ps => ps.Perfiles)
                   .HasForeignKey(p => p.PNetSystemId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(p => p.UserPNetSystemProfiles)
                   .WithOne(upsp => upsp.Perfil)
                   .HasForeignKey(upsp => upsp.ProfileId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
