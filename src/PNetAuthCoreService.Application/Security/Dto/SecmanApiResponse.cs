using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Dto
{
    public class SecmanApiResponse<T>
    {
 
    public int code { get; set; }
    public string message { get; set; } = string.Empty;
    public T? data { get; set; }
    }

}
