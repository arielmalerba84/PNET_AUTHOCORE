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
    //[Table("Profiles")]
    public class Perfil : BaseEntity, ISoftDeletable
    {
       // [Key]
       // public int ProfileId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime DateFrom { get; set; }
        public DateTime? DateTo { get; set; }

        public int PNetSystemId { get; set; }

        public PnetSystem PNetSystem { get; set; } = new PnetSystem();
        public DateTime CreatedAt { get; set; }

        public DateTime? UpdateAt { get; set; }

       // public bool IsEnabled { get; set; }

        public bool IsDeleted { get; set; }

        public List<PerfilRol> PerfilRoles { get; set; }    = new List<PerfilRol>();

        public string ProfileCode { get; set; } = string.Empty;
    }
}
