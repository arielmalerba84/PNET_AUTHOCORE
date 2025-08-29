using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Dto
{
    public class LoginResponseDto
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; } = string.Empty;

        [JsonProperty("fullname")]
        public string FullName { get; set; } = string.Empty;

        [JsonProperty("is_internal")]
        public int IsInternal { get; set; }

        [JsonProperty("file_number")]
        public string? FileNumber { get; set; }

        [JsonProperty("roles")]
        public List<string> Roles { get; set; } = new();

        [JsonProperty("token")]
        public string Token { get; set; } = string.Empty;
    }
}
