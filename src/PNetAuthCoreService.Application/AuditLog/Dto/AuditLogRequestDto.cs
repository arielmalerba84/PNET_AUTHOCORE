using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.AuditLog.Dto
{
    public class AuditLogRequestDto
    {
        
        [Required]
        public string Code { get; set; } = null!;

        [Required]
        public int RecordId { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        [StringLength(20, ErrorMessage = "El nombre de usuario no puede superar los 20 caracteres.")]
        public string? UserName { get; set; }

        [Range(1, int.MaxValue)]
        public int Page { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 10;
    }

    
}
