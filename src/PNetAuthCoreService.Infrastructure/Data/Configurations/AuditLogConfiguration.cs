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
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.TableName).HasMaxLength(255).IsUnicode(false).IsRequired();
            builder.Property(x => x.RecordId).IsRequired();
            builder.Property(x => x.Code).HasMaxLength(10).IsUnicode(false).IsRequired();
            builder.Property(x => x.Operation).HasMaxLength(100).IsUnicode(false).IsRequired();
            builder.Property(x => x.UserName).HasMaxLength(100).IsUnicode(false).IsRequired();
            builder.Property(x => x.OperationDate).IsRequired();
            builder.Property(x => x.OldValues).IsUnicode(false);
            builder.Property(x => x.NewValues).IsUnicode(false);
            builder.Property(x => x.TransactionID);
        }
    }
}
