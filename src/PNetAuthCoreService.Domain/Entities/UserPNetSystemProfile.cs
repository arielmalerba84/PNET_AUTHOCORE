using PNet.Framework.Domain.Common;
using PNet.Framework.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Domain.Entities
{
    public class UserPNetSystemProfile : BaseEntity, ISoftDeletable
    {
        public int UserPNetSystemId { get; set; }
        public UserPnetSystem UserPnetSystem { get; set; } = new UserPnetSystem();
        public int ProfileId { get; set; }
        public Perfil Perfil { get; set; } = new Perfil();
        public DateTime DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public DateTime AssignmentDate { get; set; }
        public bool IsDeleted { get; set; }
    }
}
