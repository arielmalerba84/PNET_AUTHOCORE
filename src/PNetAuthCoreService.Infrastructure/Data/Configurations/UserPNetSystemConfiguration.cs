using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UserPNetSystemConfiguration : IEntityTypeConfiguration<UserPnetSystem>
{
    public void Configure(EntityTypeBuilder<UserPnetSystem> builder)
    {
        builder.ToTable("UsersPNetSystems");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.UserId).IsRequired();
        builder.Property(x => x.PNetSystemId).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.IsDeleted).IsRequired();

        builder.HasOne(ups => ups.User)
               .WithMany(u => u.UserPnetSystems)
               .HasForeignKey(ups => ups.UserId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ups => ups.PNetSystem)
               .WithMany(ps => ps.UserSystems)
               .HasForeignKey(ups => ups.PNetSystemId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(ups => ups.UserPNetSystemProfiles)
               .WithOne(upsp => upsp.UserPnetSystem)
               .HasForeignKey(upsp => upsp.UserPNetSystemId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
