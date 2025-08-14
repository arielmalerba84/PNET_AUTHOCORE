using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Dto
{
    public  class DeleteUserResponseDto
    {
        public int Code { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<object> Data { get; set; } = new();
    }
}
