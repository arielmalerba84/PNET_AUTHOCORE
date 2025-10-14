using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Infrastructure.Data.Configurations
{
    public class PerfilRolConfiguration : IEntityTypeConfiguration<PerfilRol>
    {
        public void Configure(EntityTypeBuilder<PerfilRol> builder)
        {
            builder.ToTable("ProfilesRoles");

            //Id
            builder.HasKey(pr => pr.Id);

            //CreatedAt
            builder.Property(pr => pr.CreatedAt).IsRequired();

            //IsDeleted
            builder.Property(pr => pr.IsDeleted).IsRequired();

            //Relaciones
            builder.HasOne(pr => pr.Perfil)
                .WithMany(p => p.PerfilRoles) //lista PerfilRoles
                .HasForeignKey(pr => pr.ProfileId);  
                
            builder.HasOne(pr => pr.Rol)
                .WithMany(r => r.PerfilRoles)
                .HasForeignKey(pr => pr.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            //Control de duplicados
            builder.HasIndex(pr => new { pr.ProfileId, pr.RoleId }).IsUnique();

        }
    }
}

