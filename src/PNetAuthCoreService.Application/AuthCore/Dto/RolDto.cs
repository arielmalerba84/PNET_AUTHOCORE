using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.AuthCore.Dto
{
    public class RolDto
    {
        public int RoleId { get; set; } 

        public  string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime DateFrom { get; set; }   // NUEVO
        public DateTime? DateTo { get; set; }    // NUEVO

        public int SystemId { get; set; } // NUEVO
        public DateTime CreatedAt { get; set; } 

        public DateTime? UpdateAt { get; set; } 

        public bool IsEnabled { get; set; } 

        public bool IsDeleted { get; set; } 

    }

}
