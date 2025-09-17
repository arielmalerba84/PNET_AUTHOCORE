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
    public class UserStatusHistoryConfiguration : IEntityTypeConfiguration<UserStatusHistory>
    {
        public void Configure(EntityTypeBuilder<UserStatusHistory> builder)
        {
            builder.ToTable("UserStatusHistory");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.UserId).IsRequired();
            builder.Property(x => x.UserStateId).IsRequired();
            builder.Property(x => x.HistoryDate).IsRequired();
            builder.Property(x => x.Operator).HasMaxLength(100).IsUnicode(false).IsRequired();
            builder.Property(x => x.Comment).HasMaxLength(500).IsUnicode(false);


           

            // Relación con User
            builder.HasOne(ush => ush.User)
                .WithMany()
                .HasForeignKey(ush => ush.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación con UserState
            builder.HasOne(ush => ush.UserState)
                .WithMany()
                .HasForeignKey(ush => ush.UserStateId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
