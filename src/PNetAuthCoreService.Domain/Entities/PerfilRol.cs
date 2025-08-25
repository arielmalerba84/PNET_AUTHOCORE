using PNet.Framework.Domain.Common;
using PNet.Framework.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Domain.Entities
{
    public class PerfilRol : BaseEntity, ISoftDeletable
    {
       // public int Id { get; set; }
        public int ProfileId { get; set; }
        public Perfil? Perfil { get; set; }  
        public int RoleId { get; set; } 
        public Rol? Rol { get; set; } 
        public DateTime CreatedAt { get; set; } 
        public bool IsDeleted { get; set; } 
    }
}
