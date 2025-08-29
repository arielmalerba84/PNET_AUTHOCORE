using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Dto
{
    public class ResetPasswordResponseDto
    {
        public string Code { get; set; } = string.Empty;       

        public string Token { get; set; } = string.Empty ;

        public string Message { get; set; } = string.Empty;
    }
}
