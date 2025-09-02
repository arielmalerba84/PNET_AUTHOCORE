using PNet.Framework.Domain.Common;
using PNet.Framework.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Domain.Entities
{
    public class UserPnetSystem : BaseEntity, ISoftDeletable
    {
        //public int Id { get; set; }
        public int UserId { get; set; }

        public User User { get; set; } = new User();
        public int PNetSystemId { get; set; }
        public PnetSystem PNetSystem { get; set; } = new PnetSystem();
        public DateTime CreatedAt { get; set; }
        public bool IsDeleted { get; set; }

    }
}
