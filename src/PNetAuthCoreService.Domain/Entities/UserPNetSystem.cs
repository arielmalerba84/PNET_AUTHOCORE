using PNet.Framework.Domain.Common;
using PNet.Framework.Domain.Interfaces;


//[Auditable]

public class UserPNetSystem : BaseEntity, ISoftDeletable
{
    public int UserId { get; set; }
    public User? User { get; set; }

       
        public int PNetSystemId { get; set; }
        public PNetSystem? PNetSystem { get; set; } 
        public DateTime CreatedAt { get; set; }
        public bool IsDeleted { get; set; }

    public virtual ICollection<UserPNetSystemProfile>? UserPNetSystemProfiles { get; set; } 


}
