using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.UserPNetSystems.Dto
{
    public class PNetSystemResumeDto
    {
        public int Id { get; set; }


        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}
