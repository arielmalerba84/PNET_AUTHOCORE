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
        //public List<string> Perfiles { get; set; } = new();
        //Acá los perfiles concatenados en un solo string
        public string Profiles { get; set; } = string.Empty;


        public static List<UserWithProfilesDto> FromEntities(IEnumerable<UserPNetSystemProfile> userProfiles)
        {
            return userProfiles
                .GroupBy(up => up.UserPNetSystem!.User!.Id)
                .Select(group => new UserWithProfilesDto
                {
                    Id = group.Key,
                    UserName = group.First().UserPNetSystem!.User!.UserName,
                    FullName = group.First().UserPNetSystem!.User!.FullName,
                    Email = group.First().UserPNetSystem!.User!.Email,
                    IsInternal = group.First().UserPNetSystem!.User!.IsInternal,
                    UserStatesId = group.First().UserPNetSystem!.User!.UserStatesId,
                    // Concatenamos los nombres de perfiles separados por coma
                    Profiles = string.Join(", ", group
                        .Where(g => g.Perfil != null)
                        .Select(g => g.Perfil!.Name)
                        .Distinct())
                })
                .ToList();
        }

        // Mapeo manual desde la entidad
        //public static UserWithProfilesDto FromEntity(UserPNetSystemProfile usp)
        //{
        //    //return new UserWithProfilesDto
        //    //{
        //    //    Id = usp.UserPNetSystem!.User!.Id,
        //    //    UserName = usp.UserPNetSystem.User.UserName,
        //    //    FullName = usp.UserPNetSystem.User.FullName,
        //    //    Email = usp.UserPNetSystem.User.Email,
        //    //    IsInternal = usp.UserPNetSystem.User.IsInternal,
        //    //    UserStatesId = usp.UserPNetSystem.User.UserStatesId,
        //    //    //Perfiles = new List<string> { usp.Perfil!.Name }

        //    //};
        //}

    }

}
