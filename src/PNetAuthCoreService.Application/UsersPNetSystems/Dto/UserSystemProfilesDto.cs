using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.UsersPNetSystems.Dto
{
    public class UserSystemProfilesDto
    {
        public int UserId { get; set; }
        public User? User { get; set; }
        public int PNetSystemId { get; set; }
        public PNetSystem? PNetSystem { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsDeleted { get; set; }
        public ICollection<UserPNetSystemProfile> UserPNetSystemProfiles { get; set; } = new List<UserPNetSystemProfile>();
    }
}
