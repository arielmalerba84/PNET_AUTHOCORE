using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Role.Queries.GetRolByName;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace PNetAuthCoreService.Application.Role.Queries.GetAllRoles
{
    public record GetAllWithPaginationQuery : IRequest<PaginatedList<RolDto>>
    {
        public string? Name { get; init; }
        public DateTime? DateFrom { get; init; }
        public DateTime? DateTo { get; init; }
        public int PNetSystemId { get; init; }  
        
        [Required]
        public int PageNumber { get; init; } = 1;
        [Required]
        public int PageSize { get; init; } = 10;

    }

    public class GetAllWithPaginationQueryHandler : IRequestHandler<GetAllWithPaginationQuery, PaginatedList<RolDto>>
    {
        private readonly IRolRepository _rolRepository;
        private readonly IProfileRoleRepository _profileRoleRepository;
 

        public GetAllWithPaginationQueryHandler(IRolRepository rolRepository, IProfileRoleRepository profileRoleRepository)
        {
            _rolRepository = rolRepository;
           _profileRoleRepository = profileRoleRepository;
        }



        public async Task<PaginatedList<RolDto>> Handle(GetAllWithPaginationQuery request, CancellationToken cancellationToken)
        {

            var query = _rolRepository.GetAllRolQuery(request.Name, request.DateFrom, request.DateTo,request.PNetSystemId);


            var result = await PaginatedList<RolDto>.CreateAsync(
                    query.OrderBy(x => x.Name),
                request.PageNumber,
                request.PageSize);

            //Saber si se usa este registro en ProfileRole
            foreach (var s in result.Items)
            {
                bool hasRoles = await _profileRoleRepository.GetAllQueryable()
                            .AsNoTracking()
                            .AnyAsync(u => u.RoleId == s.Id && !u.IsDeleted, cancellationToken);

                s.IsDeleted = !(hasRoles);
            }

            return result;
        }


       
    }
}
