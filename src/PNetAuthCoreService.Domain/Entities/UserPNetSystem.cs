using PNet.Framework.Domain.Common;
using PNet.Framework.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Domain.Entities
{
    //[Auditable]

  //  [Auditable]

    public class UserPNetSystem : BaseEntity, ISoftDeletable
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
