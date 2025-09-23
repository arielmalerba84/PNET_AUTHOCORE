using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.ProfileRol.Dto
{
    public class RolResumenDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }

        public string? Code { get; set; }
        public int PNetSystemId { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
      
    }
}
