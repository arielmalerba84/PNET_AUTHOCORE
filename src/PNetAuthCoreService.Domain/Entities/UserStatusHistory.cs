using PNet.Framework.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Domain.Entities
{

    [Auditable]

    public class UserStatusHistory : BaseEntity
    {
        public int UserId { get; set; }
        public User? User { get; set; } 
        public int UserStateId { get; set; }
        public UserState? UserState { get; set; } 
        public DateTime HistoryDate { get; set; }
        public string Operator { get; set; } = string.Empty;
        public string? Comment { get; set; }
    }
}
