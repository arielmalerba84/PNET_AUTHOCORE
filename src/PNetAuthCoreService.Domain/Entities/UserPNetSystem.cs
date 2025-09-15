using PNet.Framework.Domain.Common;
using PNet.Framework.Domain.Interfaces;


//[Auditable]

public class UserPnetSystem : BaseEntity, ISoftDeletable
{
    public int UserId { get; set; }
    public User? User { get; set; }

       
        public int PNetSystemId { get; set; }
        public PNetSystem? PNetSystem { get; set; } 
        public DateTime CreatedAt { get; set; }
        public bool IsDeleted { get; set; }



    public ICollection<UserPNetSystemProfile> UserPNetSystemProfiles { get; set; } = new List<UserPNetSystemProfile>();


}
