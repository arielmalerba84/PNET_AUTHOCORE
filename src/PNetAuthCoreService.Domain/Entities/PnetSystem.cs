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
    public class PNetSystem : BaseEntity, ISoftDeletable
    {
        public bool IsDeleted { get; set; }

        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string SystemXApiKey { get; set; } = string.Empty;
        public string SystemCode { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdateAt { get; set; }
        public bool IsEnabled { get; set; } = true;
        public ICollection<Perfil> Perfiles { get; set; } = new List<Perfil>();
        public ICollection<Rol> Roles { get; set; } = new List<Rol>();

        public string RegistrationXApiKey { get; set; } = string.Empty;

    }
}
