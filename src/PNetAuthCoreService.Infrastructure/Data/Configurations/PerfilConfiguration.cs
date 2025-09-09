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
    public class PerfilConfiguration : IEntityTypeConfiguration<Perfil>
    {
        public void Configure(EntityTypeBuilder<Perfil> builder)
        {
            builder.ToTable("Profiles"); // define el nombre de la tabla

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                .IsUnicode(false)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(p => p.Description)
                   .HasMaxLength(500);

            builder.Property(p => p.DateFrom)
                   .IsRequired();

            builder.Property(p => p.DateTo)
                   .IsRequired(false);

            builder.Property(p => p.PNetSystemId)
                   .IsRequired();

            builder.Property(p => p.CreatedAt)
                   .IsRequired();

            builder.Property(p => p.UpdateAt)
                   .IsRequired(false);

            builder.Property(p => p.IsDeleted)
                   .IsRequired();

            builder.HasOne(p => p.PNetSystem)
                 .WithMany() 
                 .HasForeignKey(p => p.PNetSystemId)
                 .OnDelete(DeleteBehavior.Restrict);

            builder.Property(p => p.ProfileCode)
                .IsUnicode(false)
                   .HasMaxLength(20)
                   .IsRequired();
        }
    }
}
