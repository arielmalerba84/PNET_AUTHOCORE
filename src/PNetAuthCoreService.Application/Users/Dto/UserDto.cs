using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Dto
{
    public class UserDto
    {
        //[Key]
        public int Id { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;

       // public string? Perfiles { get; set; } = string.Empty;
        public bool IsInternal { get; set; }

        public int UserStatesId { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdateAt { get; set; }
      //  public bool IsEnabled { get; set; }
        public bool IsDeleted { get; set; }

        public bool IsRoot { get; set; }
    }
}
