using PNet.Framework.Domain.Common;
using PNet.Framework.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Domain.Entities
{
    [Auditable]
    public class User : BaseEntity, ISoftDeletable
    {

        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;

        public bool IsInternal { get; set; }

        public int UserStatesId { get; set; }
        public virtual UserState? UserState { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdateAt { get; set; }
        public bool IsRoot { get; set; }
        public bool IsDeleted { get; set; }

      //  public List<int> Profiles { get; set; } = [];

        public virtual ICollection<UserPNetSystem>? UserPNetSystems { get; set; }

        
    }
}
