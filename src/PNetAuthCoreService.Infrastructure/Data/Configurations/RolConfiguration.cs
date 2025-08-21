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
<<<<<<< HEAD
=======
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
>>>>>>> develop

            builder.Property(r => r.Name)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(p => p.Code)
                .HasMaxLength(10)
               .IsRequired();

            builder.Property(r => r.Description)
                   .HasMaxLength(500);

            builder.Property(p => p.PNetSystemId)
               .IsRequired();

            builder.Property(r => r.CreatedAt)
                   .IsRequired();

            builder.Property(r => r.UpdateAt)
                   .IsRequired(false);

<<<<<<< HEAD
            //builder.Property(r => r.IsEnabled)
            //       .IsRequired();

=======
>>>>>>> develop
            builder.Property(r => r.IsDeleted)
                   .IsRequired();
        }
    }
}
