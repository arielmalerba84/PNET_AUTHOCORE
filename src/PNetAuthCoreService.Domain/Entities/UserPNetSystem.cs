using PNet.Framework.Domain.Common;
using PNet.Framework.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Domain.Entities
{
    public class UserPNetSystem : BaseEntity, ISoftDeletable
    {
        //public int Id { get; set; }
        public int UserId { get; set; }

        public User User { get; set; } = new User();
        public int PNetSystemId { get; set; }
        public virtual PNetSystem? PNetSystem { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsDeleted { get; set; }

        public virtual ICollection<UserPNetSystemProfile>? UserPNetSystemProfiles { get; set; }

    }
}
