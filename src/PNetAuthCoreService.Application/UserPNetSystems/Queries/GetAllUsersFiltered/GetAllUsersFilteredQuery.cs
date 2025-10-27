using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.UserPNetSystems.Dto;
using PNetAuthCoreService.Application.Users.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.UserPNetSystems.Queries.GetAllUsersFiltered
{
    public record GetAllUsersFilteredQuery : IRequest<PaginatedList<UserWithProfilesDto>>
    {
        public int? UserId { get; set; }
        public int? PNetSystemId { get; set; }       // opcional
        public int? ProfileId { get; set; }          // opcional
        public string? Search { get; set; }          // opcional (fullname, username o email)
        public bool? IsInternal { get; set; }        // opcional
        public int? UserStateId { get; set; }        // opcional

        [Required]
        public int? PageNumber { get; set; }         // obligatorio (nullable)

        [Required]
        public int? PageSize { get; set; }           // obligatorio (nullable)
    }

    public class GetUsersBySystemIdQueryHandler : IRequestHandler<GetAllUsersFilteredQuery, PaginatedList<UserWithProfilesDto>>
    {
        private readonly IUserPNetSystemRepository _userPNetSystemRepository;

        public GetUsersBySystemIdQueryHandler(IUserPNetSystemRepository userPNetSystemRepository)
        {
            _userPNetSystemRepository = userPNetSystemRepository;
        }

        public async Task<PaginatedList<UserWithProfilesDto>> Handle(GetAllUsersFilteredQuery request, CancellationToken cancellationToken)
        {
          // Obtenemos la consulta base de la capa de repositorio(IQueryable),
          // aplicando todos los filtros dinámicos (userId, pnetSystemId, profileId, search, etc.)
        var query = _userPNetSystemRepository
            .GetUsersFilteredQueryable(
                request.UserId,
                request.PNetSystemId,
                request.ProfileId,
                request.Search,
                request.IsInternal,
                request.UserStateId)
        // Agrupamos los registros por usuario para poder consolidar los perfiles
        .GroupBy(usp => usp.UserPNetSystem!.User!)
        // Proyectamos cada grupo a un DTO temporal que contiene el usuario y la lista de perfiles
        .Select(g => new UserWithProfilesTemp
        {
            User = g.Key, // La clave del grupo es el usuario
                          //  Concatenamos los nombres de los perfiles (en vez de List<string>)
            Perfiles = string.Join(", ", g
                        .Where(x => x.Perfil != null)
                        .Select(x => x.Perfil!.Name)
                        .Distinct())
        })
       
        .OrderBy(u => u.User.Email);

           
            var paginated = await PaginatedList<UserWithProfilesTemp>.CreateAsync(
                query,
                request.PageNumber!.Value,
                request.PageSize!.Value
            );

            // Mapeo manual del DTO temporal al DTO final que se devolverá a la API
            var items = paginated.Items.Select(item => new UserWithProfilesDto
            {
                Id = item.User.Id, 
                UserName = item.User.UserName, 
                FullName = item.User.FullName, 
                Email = item.User.Email,
                IsInternal = item.User.IsInternal, 
                UserStatesId = item.User.UserStatesId, 
                Profiles = item.Perfiles 
            }).ToList();

            
            return new PaginatedList<UserWithProfilesDto>(
                items, 
                paginated.TotalCount, 
                request.PageNumber.Value, 
                request.PageSize.Value 


            );
        }

        // DTO temporal para facilitar la agrupación y mapeo
        // No se expone fuera del handler
        private class UserWithProfilesTemp
        {
            public User User { get; set; } = null!;
            public string Perfiles { get; set; } = string.Empty;
            //public List<string> Profiles { get; set; } = new();
        }
    }
}
