using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.PnetSystems.Dto
{
    public class PnetSystemsDto
    {
        public bool IsDeleted { get; set; }


        [Key]
<<<<<<< HEAD
       // [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
=======
>>>>>>> develop
        public int Id { get; set; }


        public string Name { get; set; } = string.Empty;


        public string? Description { get; set; }


        public string SystemXApiKey { get; set; } = string.Empty;


        public string? SystemCode { get; set; }


        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


        public DateTime? UpdateAt { get; set; }


        public bool IsEnabled { get; set; } = true;

    }
}
