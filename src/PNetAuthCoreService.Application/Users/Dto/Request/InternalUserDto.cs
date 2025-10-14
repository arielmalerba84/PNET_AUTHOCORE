using Newtonsoft.Json;
using PNetAuthCoreService.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Dto.Request
{
    public class InternalUserDto : IInternalUserCreationData
    {
        [JsonProperty("email")]
        public string Email { get; set; } = string.Empty;
        [JsonProperty("systemCode")]
        public string SystemCode { get; set; } = string.Empty;
        [JsonProperty("profileCode")]
        public string ProfileCode { get; set; } = string.Empty;

        public string SystemApiKey { get; set; } = string.Empty;
        public bool IsInternal => true;
    }
}
