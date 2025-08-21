using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Profile.Dto
{
    public class PerfilDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime DateFrom { get; set; }   
        public DateTime? DateTo { get; set; }    

        public int PNetSystemId { get; set; } 
        public DateTime CreatedAt { get; set; }

        public DateTime? UpdateAt { get; set; }

<<<<<<< HEAD
       // public bool IsEnabled { get; set; }

=======
>>>>>>> develop
        public bool IsDeleted { get; set; }
    }
}
