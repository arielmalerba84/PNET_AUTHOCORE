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

            //builder.Property(x => x.Id).ValueGeneratedOnAdd();


            builder.Property(r => r.Name)
                   .HasMaxLength(100)
                   .IsUnicode(false)
                   .IsRequired();

            builder.Property(p => p.Code)
                .HasMaxLength(10)
                .IsUnicode(false)
               .IsRequired();

            builder.Property(r => r.Description)
                .IsUnicode(false)
                   .HasMaxLength(500);

            builder.Property(p => p.PNetSystemId)
               .IsRequired();

            builder.Property(r => r.CreatedAt)
                   .IsRequired();

            builder.Property(r => r.UpdateAt)
                   .IsRequired(false);

            builder.Property(r => r.IsDeleted)
                   .IsRequired();


            builder.HasOne(p => p.PNetSystem)
                 .WithMany()
                 .HasForeignKey(p => p.PNetSystemId)
                 .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
