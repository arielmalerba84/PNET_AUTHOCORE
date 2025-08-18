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
    public class RolConfiguration : IEntityTypeConfiguration<Rol>
    {
        public void Configure(EntityTypeBuilder<Rol> builder)
        {
            builder.ToTable("Roles");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Name)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(r => r.Description)
                   .HasMaxLength(500);

            builder.Property(r => r.CreatedAt)
                   .IsRequired();

            builder.Property(r => r.UpdateAt)
                   .IsRequired(false);

            //builder.Property(r => r.IsEnabled)
            //       .IsRequired();

            builder.Property(r => r.IsDeleted)
                   .IsRequired();
        }
    }
}
