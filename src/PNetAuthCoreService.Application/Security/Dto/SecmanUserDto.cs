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

        public int id { get; set; }
        public string email { get; set; } = string.Empty;
        public string fullname { get; set; } = string.Empty ;
        public string status { get; set; } = string.Empty;
        public string? cuitcuil { get; set; }
        public string comment { get; set; } = string.Empty;
        public int is_internal { get; set; }
        public int number_of_retries { get; set; }
        public DateTime last_login { get; set; }
        public DateTime created {  get; set; }
        public DateTime updated { get; set; }
        public List<string> role { get; set; } = new();
    }
}
