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
    public class User : BaseEntity,ISoftDeletable
    {
        

        [Key]
        public int UserId { get; set; }

        public string UserName { get; set; }=string.Empty;

        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;

        public string? Perfiles { get; set; } = string.Empty;
        public bool IsInternal  { get; set; }
        
        public int UserStatesId {  get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
         public bool IsEnabled { get; set; }
        public bool IsDeleted { get; set; }
    }
}
