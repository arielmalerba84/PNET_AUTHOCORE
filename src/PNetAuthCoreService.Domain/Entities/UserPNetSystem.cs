using PNet.Framework.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Domain.Entities
{
    [Auditable]
    public class UserPNetSystem
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int PnetSystemId { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsDeleted { get; set; }

    }
}
