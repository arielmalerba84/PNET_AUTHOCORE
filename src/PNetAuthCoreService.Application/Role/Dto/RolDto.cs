using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Role.Dto
{
    public class RolDto
    {
       public int Id { get; set; } 

        public  string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Code { get; set; } = string.Empty;
        public DateTime DateFrom { get; set; }   
        public DateTime? DateTo { get; set; }    
        public int PNetSystemId { get; set; } 
        public DateTime CreatedAt { get; set; } 
        public DateTime? UpdateAt { get; set; } 

       // public bool IsEnabled { get; set; } 

        public bool IsDeleted { get; set; } 

    }

}
