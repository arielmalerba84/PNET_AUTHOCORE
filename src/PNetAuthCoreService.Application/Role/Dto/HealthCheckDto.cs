using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Role.Dto
{
    public class HealthCheckDto
    {
       public string Service_name { get; set; } = string.Empty; 
       
       public bool status { get; set; } 

       public DateTime Date { get; set; }

    }
}
