using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Dto.Response
{
    public  class CreateUserResponseDto
    {
        public int UserId { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool Success { get; set; }
    }
}
