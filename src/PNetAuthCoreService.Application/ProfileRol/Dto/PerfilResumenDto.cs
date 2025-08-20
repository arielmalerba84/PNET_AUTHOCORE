using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.ProfileRol.Dto
{
    public class PerfilResumenDto
    {

        public int Id { get; set; }
        public string? Nombre { get; set; }
        public int SystemId { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime? DateTo { get; set; }

        public List<RolResumenDto> Roles { get; set; } = new();

    }
}
