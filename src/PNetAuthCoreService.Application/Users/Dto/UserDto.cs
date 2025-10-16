using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Domain.Entities;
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

        public int Id { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;

        public string? ProfilesName { get; set; } = string.Empty;
        public bool IsInternal { get; set; }

        public int UserStatesId { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdateAt { get; set; }

        public bool IsDeleted { get; set; }

        public bool IsRoot { get; set; }

        public ICollection<PerfilDto>? Profiles { get; set; }


    }
}
