using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Dto
{
    public class SecmanRolesData
    {
        [JsonProperty("description")]
        public string Description { get; set; } = string.Empty;

        [JsonProperty("redirect_url")]
        public string RedirectUrl { get; set; } = string.Empty;

        [JsonProperty("rols")]
        public List<SecmanRol> Roles { get; set; } = new();

       
    }
}
