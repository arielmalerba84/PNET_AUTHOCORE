using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Profile.Dto
{
    public class PerfilDto
    {
        public int ProfileId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime DateFrom { get; set; }   
        public DateTime? DateTo { get; set; }    

        public int SystemId { get; set; } 
        public DateTime CreatedAt { get; set; }

        public DateTime? UpdateAt { get; set; }

        public bool IsEnabled { get; set; }

        public bool IsDeleted { get; set; }
    }
}
