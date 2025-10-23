using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.UserPNetSystems.Dto
{
    public class UserWithProfilesDto
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsInternal { get; set; }
        public int? UserStatesId { get; set; }
        public List<string> Profiles { get; set; } = new();
   
    // Mapeo manual desde la entidad
        public static UserWithProfilesDto FromEntity(UserPNetSystemProfile usp)
        {
            return new UserWithProfilesDto
            {
                Id = usp.UserPNetSystem!.User!.Id,
                UserName = usp.UserPNetSystem.User.UserName,
                FullName = usp.UserPNetSystem.User.FullName,
                Email = usp.UserPNetSystem.User.Email,
                IsInternal = usp.UserPNetSystem.User.IsInternal,
                UserStatesId = usp.UserPNetSystem.User.UserStatesId,
                Profiles = new List<string> { usp.Perfil!.Name }
            };
        }

}

}
