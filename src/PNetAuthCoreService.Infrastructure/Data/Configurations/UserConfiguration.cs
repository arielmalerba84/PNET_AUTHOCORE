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
           // builder.HasKey(x => x.UserId);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(t => t.UserName).HasMaxLength(100).IsRequired();
            builder.Property(t => t.FullName).HasMaxLength(250);
            builder.Property(t => t.Email).HasMaxLength(150).IsRequired();
            builder.Property(t => t.CreatedAt).IsRequired();
            builder.Property(t => t.UpdateAt);
            builder.Property(t => t.IsRoot).HasDefaultValue(0);
            builder.Property(t => t.IsDeleted).IsRequired();


        }
       
    }
}
