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
    public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.ToTable("AuditLogs");

            builder.HasKey(a => a.Id);

            //asegura que EF Core no intente setear Id manualmente
            builder.Property(a => a.Id)
                   .ValueGeneratedOnAdd();

            builder.Property(a => a.TableName)
                   .HasMaxLength(255)
                   .IsRequired();

            builder.Property(a => a.RecordId)
                   .IsRequired();

            builder.Property(a => a.Code)
                   .HasMaxLength(10)
                   .IsRequired();

            builder.Property(a => a.Operation)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(a => a.UserName)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(a => a.OperationDate)
                   .IsRequired();

            builder.Property(a => a.OldValues)
                   .HasColumnType("nvarchar(max)");

            builder.Property(a => a.NewValues)
                   .HasColumnType("nvarchar(max)");

            builder.Property(a => a.TransactionID)
                   .IsRequired();
        }
    }
}