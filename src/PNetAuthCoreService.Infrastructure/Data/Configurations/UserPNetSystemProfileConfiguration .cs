using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Infrastructure.Data.Configurations
{
    public class UserPNetSystemProfileConfiguration : IEntityTypeConfiguration<UserPNetSystemProfile>
    {
        public void Configure(EntityTypeBuilder<UserPNetSystemProfile> builder)
        {
            builder.ToTable("UsersPNetSystemsProfiles");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.UserPNetSystemId).IsRequired();
            builder.Property(x => x.ProfileId).IsRequired();
            builder.Property(x => x.DateFrom).IsRequired();
            builder.Property(x => x.DateTo);
            builder.Property(x => x.AssignmentDate).IsRequired();
            builder.Property(x => x.IsDeleted).IsRequired();

            // Relación con UserPnetSystem
            builder.HasOne(upsp => upsp.UserPNetSystem)
                .WithMany(ups => ups.UserPNetSystemProfiles)
                .HasForeignKey(upsp => upsp.UserPNetSystemId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            // Relación con Perfil
            builder.HasOne(upsp => upsp.Perfil)
                .WithMany(p => p.UserPNetSystemProfiles)
                .HasForeignKey(upsp => upsp.ProfileId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();


          
        }
    }
}
