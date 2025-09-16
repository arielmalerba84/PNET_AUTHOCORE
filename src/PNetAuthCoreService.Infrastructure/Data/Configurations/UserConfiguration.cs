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
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {

        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(t => t.UserName).HasMaxLength(150).IsUnicode(false).IsRequired();
            builder.Property(t => t.FullName).HasMaxLength(250).IsUnicode(false).IsRequired();
            builder.Property(t => t.Email).HasMaxLength(150).IsUnicode(false).IsRequired();
            builder.Property(t => t.CreatedAt).IsRequired();
            builder.Property(t => t.UpdateAt);
            builder.Property(t => t.IsRoot).IsRequired().HasDefaultValue(false);
            builder.Property(t => t.IsDeleted).IsRequired();
            builder.Property(t => t.UserStatesId)
              .IsRequired();

            builder.HasOne(u => u.UserState)
                .WithMany()
                .HasForeignKey(u => u.UserStatesId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            // Ignorar la propiedad UserPNetSystems durante las operaciones de crear/actualizar
           // builder.Ignore(u => u.UserPNetSystems);
        }

    }
}
