using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Domain.Entities
{
    public class PerfilRol
    {
        public int Id { get; set; }
        public int ProfileId { get; set; }
        public Perfil Perfil { get; set; }  = new Perfil(); 
        public int RoleId { get; set; } 
        public Rol Rol { get; set; } = new Rol();
        public DateTime CreatedAt { get; set; } 
        public bool IsDeleted { get; set; } 
    }
}
