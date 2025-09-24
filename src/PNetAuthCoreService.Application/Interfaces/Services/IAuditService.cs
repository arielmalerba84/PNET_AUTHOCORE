using PNetAuthCoreService.Application.AuditLog.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Interfaces.Services
{
    public interface IAuditService
    {
       Task<PagedAuditLogResponseDto> GetAuditLogsAsync(AuditLogRequestDto request);
    }
}
