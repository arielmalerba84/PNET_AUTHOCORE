using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Dto
{
    public class LoginResponseDto
    {
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Token {  get; set; } = string.Empty;  
        //public int UserIdSecman {  get; set; }  
        //public int UserId { get; set;}
        //public string Email { get; set;} = string.Empty;
        //public string FullName { get; set;} = string.Empty ;
        //public bool IsInternal { get; set; }
        //public List<string> Permissions { get; set; } = new List<string> ();
    }
}
