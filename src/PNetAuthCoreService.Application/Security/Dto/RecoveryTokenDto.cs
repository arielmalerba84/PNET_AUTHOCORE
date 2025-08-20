using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Dto
{
     public class RecoveryTokenDto
    {
       // [JsonProperty("code")]
       //public int Code { get; set; }

       // [JsonProperty("data")]
       // public List<object> Data { get; set; } = new();

        [JsonProperty("token")]
        public string Token { get; set; } = string.Empty;


    }
}
