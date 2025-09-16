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
    public class UserPNetSystemConfiguration : IEntityTypeConfiguration<UserPNetSystem>
    {
        public void Configure(EntityTypeBuilder<UserPNetSystem> builder)
        {
            builder.ToTable("UsersPNetSystems");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.UserId).IsRequired();
            builder.Property(x => x.PNetSystemId).IsRequired();
            builder.Property(x => x.CreatedAt).IsRequired();
            builder.Property(x => x.IsDeleted).IsRequired();


            builder.HasOne(ups => ups.User)
            .WithMany(u => u.UserPNetSystems)
            .HasForeignKey(ups => ups.UserId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ups => ups.PNetSystem)
                .WithMany()
                .HasForeignKey(ups => ups.PNetSystemId)
                .OnDelete(DeleteBehavior.Restrict);


            //builder.HasOne(ups => ups.User)
            //   .WithMany(u => u.UserPnetSystems)
            //   .HasForeignKey(ups => ups.UserId)
            //   .OnDelete(DeleteBehavior.Cascade);

            //builder.HasOne(ups => ups.PNetSystem)
            //       .WithMany(ps => ps.UserSystems)
            //       .HasForeignKey(ups => ups.PNetSystemId)
            //       .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(ups => ups.UserPNetSystemProfiles)
                   .WithOne(upsp => upsp.UserPNetSystem)
                   .HasForeignKey(upsp => upsp.UserPNetSystemId)
                   .OnDelete(DeleteBehavior.Cascade);
            //builder.HasOne(ups => ups.User)
            //   .WithMany()
            //   .HasForeignKey(ups => ups.UserId)
            //   .OnDelete(DeleteBehavior.Cascade);

            //// Relación con PnetSystem
            //builder.HasOne(ups => ups.PNetSystem)
            //    .WithMany()
            //    .HasForeignKey(ups => ups.PNetSystemId)
            //    .OnDelete(DeleteBehavior.Cascade)
            //    .IsRequired();
        }
    }
}
