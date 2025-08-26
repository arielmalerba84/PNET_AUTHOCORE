using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Domain.Entities
{
    public class AuditLog
    {
        public int Id { get; set; }
        public string TableName { get; set; } = null!;
        public int RecordId { get; set; }
        public string Code { get; set; } = null!;
        public string Operation { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public DateTime OperationDate { get; set; } = DateTime.UtcNow;
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        public Guid TransactionID { get; set; } = Guid.NewGuid();

    }
}
