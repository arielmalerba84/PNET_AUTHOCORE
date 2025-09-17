using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Dto
{
    public class LoginSecmanResponseDto
    {
  
        public int id { get; set; }
        public string email { get; set; } = string.Empty;
        public string fullname { get; set; } = string.Empty;
        public int is_internal { get; set; }
        public string? file_number { get; set; }
        public List<string> roles { get; set; } = new();
        public string token { get; set; } = string.Empty;
    }
}
