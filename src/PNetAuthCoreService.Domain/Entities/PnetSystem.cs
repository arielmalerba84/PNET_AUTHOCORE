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
    [Table("Systems")]
    public class PnetSystem : BaseEntity, ISoftDeletable
    {
        public bool IsDeleted { get; set; }


        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SystemId { get; set; }


        public string Name { get; set; } = string.Empty;


        public string? Description { get; set; }


        public string SystemXApiKey { get; set; } = string.Empty;


        public string? SystemCode { get; set; }


        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


        public DateTime? UpdateAt { get; set; }


        public bool IsEnabled { get; set; } = true;

        //private bool _done;
        //public bool Done
        //{
        //    get => _done;
        //    set
        //    {
        //        if (value && !_done)
        //        {
        //            AddDomainEvent(new PnetSystemCompletedEvent(this));
        //        }

        //        _done = value;
        //    }
        //}

    }
}
