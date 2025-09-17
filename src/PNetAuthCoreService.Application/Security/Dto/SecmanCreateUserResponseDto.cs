using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Dto
{
    public class SecmanCreateUserResponseDto
    {
       // [JsonProperty("id")]
        public int id { get; set; }

        //[JsonProperty("email")]
        public string email { get; set; } = string.Empty;

        //[JsonProperty("fullname")]
        public string fullname { get; set; } = string.Empty;

        //[JsonProperty("number_of_retries")]
        public int number_of_retries { get; set; }

        //[JsonProperty("status_id")]
        public int status_id { get; set; }

        //[JsonProperty("last_login")]
        public DateTime? last_login { get; set; }

        //[JsonProperty("comment")]
        public string comment { get; set; } = string.Empty;

        //[JsonProperty("created")]
        public DateTime created { get; set; }

        //[JsonProperty("updated")]
        public DateTime updated { get; set; }
    }
}
