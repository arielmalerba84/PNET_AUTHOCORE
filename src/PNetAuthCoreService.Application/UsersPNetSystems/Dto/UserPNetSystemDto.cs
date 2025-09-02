using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.UsersPNetSystems.Dto
{
    public class UserPNetSystemDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int PnetSystemId { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}
