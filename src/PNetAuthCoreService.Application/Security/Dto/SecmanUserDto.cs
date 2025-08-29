using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Dto
{
    public class SecmanUserDto
    {
        [JsonProperty("id")]  
        public int Id { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; } = string.Empty;

        [JsonProperty("fullname")]  
        public string FullName { get; set; } = string.Empty ;


        [JsonProperty("status")]
        public string Status { get; set; } = string.Empty;

        [JsonProperty("cuitcuil")]
        public string? CuitCuil { get; set; }


        [JsonProperty("comment")]
        public string Comment { get; set; } = string.Empty;

        [JsonProperty("number_of_retries")]
        public int NumberOfRetries { get; set; }

        [JsonProperty("last_login")]
        public DateTime LastLogin { get; set; }

        [JsonProperty("created")]
        public DateTime Created {  get; set; }

        [JsonProperty("updated")]
        public DateTime Updated { get; set; }

        [JsonProperty("role")]
        public List<string> Role { get; set; } = new();
    }
}
