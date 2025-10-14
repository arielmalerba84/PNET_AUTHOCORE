using PNet.Framework.Domain.Common;
using PNet.Framework.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Domain.Entities
{

  //  [Auditable]

    public class UserState : BaseEntity,ISoftDeletable
    {
      //  public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int? SecmanStatesId { get; set; }

        public bool IsEnabled { get; set; }

  

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdateAt { get; set; }

        public bool IsDeleted { get; set; }
    }
}
