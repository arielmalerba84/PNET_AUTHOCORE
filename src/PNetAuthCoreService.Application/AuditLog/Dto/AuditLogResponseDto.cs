using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.AuditLog.Dto
{
    public class AuditLogResponseDto
    {
        public int Id { get; set; }
        public string TableName { get; set; } = null!;
        public int RecordId { get; set; }
        public string Code { get; set; } = null!;
        public string Operation { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public DateTime OperationDate { get; set; }
        public string? OldValues { get; set; }
        // public string? NewValues { get; set; }
        // public Guid? TransactionID { get; set; }

    }
    public class PagedAuditLogResponseDto
    {
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public List<AuditLogResponseDto> AuditLogs { get; set; } = new List<AuditLogResponseDto>();
    }
}
