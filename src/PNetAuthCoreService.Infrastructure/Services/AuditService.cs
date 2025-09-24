using Microsoft.EntityFrameworkCore;
using PNetAuthCoreService.Application.AuditLog.Dto;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Infrastructure.Services
{
    public class AuditService : IAuditService
    {

        private readonly ApplicationDbContext _context;

        public AuditService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<PagedAuditLogResponseDto> GetAuditLogsAsync(AuditLogRequestDto request)
        {
            var query = _context.AuditLogs.AsQueryable();

            // Aplicar filtros básicos
            query = query.Where(a => a.Code == request.Code && a.RecordId == request.RecordId);

            // Filtrar por rango de fechas
            if (request.FromDate.HasValue)
                query = query.Where(a => a.OperationDate >= request.FromDate.Value);

            if (request.ToDate.HasValue)
                query = query.Where(a => a.OperationDate <= request.ToDate.Value);

            // Si no hay fechas, aplicar rango por defecto (último mes)
            if (!request.FromDate.HasValue && !request.ToDate.HasValue)
            {
                var defaultFromDate = DateTime.UtcNow.AddMonths(-1);
                query = query.Where(a => a.OperationDate >= defaultFromDate);
            }

            // Filtrar por usuario (si se proporciona)
            if (!string.IsNullOrEmpty(request.UserName))
                query = query.Where(a => a.UserName.Contains(request.UserName));

            // Ordenar por fecha descendente
            query = query.OrderByDescending(a => a.OperationDate);

            // Obtener el total de registros
            var totalCount = await query.CountAsync();

            // Aplicar paginación
            var auditLogs = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            // Mapear a DTO
            var auditLogsDto = auditLogs.Select(a => new AuditLogResponseDto
            {
                Id = a.Id,
                TableName = a.TableName,
                RecordId = a.RecordId,
                Code = a.Code,
                Operation = a.Operation,
                UserName = a.UserName,
                OperationDate = a.OperationDate,
                OldValues = a.OldValues
                //    NewValues = a.NewValues,
                // TransactionID = a.TransactionID
            }).ToList();

            return new PagedAuditLogResponseDto
            {
                TotalCount = totalCount,
                Page = request.Page,
                PageSize = request.PageSize,
                AuditLogs = auditLogsDto
            };
        }
    }
}
