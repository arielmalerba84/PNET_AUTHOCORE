using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.ProfileRol.Dto
{
    public class AvailableRolesByPerfilDto
    {
        //public PerfilResumenDto Perfil { get; set; } = new ();

        public List<RolResumenDto> Roles { get; set; } = new();
    }
}
