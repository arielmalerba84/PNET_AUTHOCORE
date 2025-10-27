using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class PerfilConfiguration : IEntityTypeConfiguration<Perfil>
{
    public void Configure(EntityTypeBuilder<Perfil> builder)
    {
        builder.ToTable("Profiles");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name).HasMaxLength(100).IsUnicode(false).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(500).IsUnicode(false);
        builder.Property(p => p.ProfileCode).HasMaxLength(10).IsUnicode(false).IsRequired();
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

        builder.HasMany(p => p.PerfilRoles)
       .WithOne(pr => pr.Perfil)
       .HasForeignKey(pr => pr.ProfileId)
       .OnDelete(DeleteBehavior.Cascade);

    }
}
