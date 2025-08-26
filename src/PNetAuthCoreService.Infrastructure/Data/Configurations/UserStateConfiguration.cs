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
    public class UserStateConfiguration
    {
        public void Configure(EntityTypeBuilder<UserState> builder)
        {
            builder.ToTable("UserStates");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(t => t.Name).HasMaxLength(100).IsRequired();
            builder.Property(t => t.Description).HasMaxLength(500);
            builder.Property(t => t.CreatedAt).IsRequired();
            builder.Property(t => t.UpdateAt);
            builder.Property(t => t.IsEnabled).IsRequired();
            builder.Property(t => t.IsDeleted).IsRequired();


        }
    }
}
