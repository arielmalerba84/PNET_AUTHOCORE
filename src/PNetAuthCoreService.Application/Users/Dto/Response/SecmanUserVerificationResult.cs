using PNetAuthCoreService.Application.Common.Enums;
using PNetAuthCoreService.Application.Security.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Dto.Response
{
    public class SecmanUserVerificationResult
    {
        public SecmanUserAction Action { get; set; }
        public SecmanUserDto? User { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
