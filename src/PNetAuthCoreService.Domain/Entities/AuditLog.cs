using PNet.Framework.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Domain.Entities
{
    public class AuditLog : BaseEntity
    {
        public string TableName { get; set; } = string.Empty;
        public int RecordId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Operation { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public DateTime OperationDate { get; set; }
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        public Guid? TransactionID { get; set; }
    }
}
