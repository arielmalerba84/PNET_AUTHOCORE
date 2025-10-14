using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PNetAuthCoreService.Application.AuditLog.Dto;
using PNetAuthCoreService.Application.Interfaces.Services;

namespace PNetAuthCoreService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuditController : ControllerBase
    {
        private readonly IAuditService _auditService;

        public AuditController(IAuditService auditService)
        {
            _auditService = auditService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedAuditLogResponseDto>> GetAuditLogs([FromQuery] AuditLogRequestDto request)
        {
            // Validar manualmente el modelo
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Validar fechas
            if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate)
                return BadRequest("La fecha desde no puede ser mayor que la fecha hasta.");

            try
            {
                var result = await _auditService.GetAuditLogsAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error interno del servidor: " + ex.Message);
            }
        }
    }
}
