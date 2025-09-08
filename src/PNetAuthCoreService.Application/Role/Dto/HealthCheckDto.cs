using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Role.Dto
{
    public class HealthCheckDto
    {
       public string service_name { get; set; } = string.Empty; 
       
       public bool status { get; set; } 

       public DateTime date { get; set; }

    }
}
