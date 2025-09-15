using PNet.Framework.Aplication.Common.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Dto
{
    public class CreateInternalUserResponseDto 
    {
        public string Email { get; set; } = string.Empty;
        public int UserStateId { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsInternal { get; set; }
        public int PNetSystemId { get; set; }
        public List<string> Profiles { get; set; } = new List<string>();
    }

    
}
