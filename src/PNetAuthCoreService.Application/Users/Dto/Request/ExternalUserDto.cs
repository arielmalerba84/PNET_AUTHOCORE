using PNetAuthCoreService.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Dto.Request
{
    public class ExternalUserDto : IExternalUserCreationData
    {
        public string Email { get; set; } = string.Empty;
        public string SystemCode { get; set; } = string.Empty;

        public string SystemApiKey {  get; set; } = string.Empty;   
        public string ProfileCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public bool IsInternal =>  false;
        // public string? Password { get; set; }
    }
}
