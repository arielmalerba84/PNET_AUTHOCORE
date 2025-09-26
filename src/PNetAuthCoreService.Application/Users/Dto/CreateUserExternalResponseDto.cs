using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Dto
{
    public class CreateUserExternalResponseDto
    {
        public string UserName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int UserStateId { get; set; }
        public bool IsDeleted { get; set; } 
        public bool IsInternal { get; set; }
        public int PNetSystemId { get; set; }
        public string Password { get; set; } = string.Empty;
        public List<string> Profiles { get; set; } = new List<string>();
    }


}
