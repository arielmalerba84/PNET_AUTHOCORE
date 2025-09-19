using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.ProfileRol.Dto;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.ProfileRol.Queries.GetRolesByProfileId
{
    public record GetRolesByProfileIdQuery : IRequest<ResultResponse<RolesByProfileDto>>
    {
        public int ProfileId { get; set; }
    }

    public class GetRolesByProfileIdQueryHandler : IRequestHandler<GetRolesByProfileIdQuery, ResultResponse<RolesByProfileDto>>
    {
        private readonly IProfileRoleRepository _profileRoleRepository;

        public GetRolesByProfileIdQueryHandler(IProfileRoleRepository profileRoleRepository)
        {
            _profileRoleRepository = profileRoleRepository;
        }

        public async Task<ResultResponse<RolesByProfileDto>> Handle(GetRolesByProfileIdQuery request, CancellationToken cancellationToken)
        {
            var relaciones = await _profileRoleRepository.GetRolesbyProfileIdAsync(request.ProfileId)
                               ?? new List<Domain.Entities.PerfilRol>();

            var roles = relaciones
                .Where(r => r.Rol != null)
                .Select(r => new RolResumenDto
                {
                    Id = r.Rol!.Id,
                    Name = r.Rol.Name,
                    Code = r.Rol.Code,
                    DateFrom = r.Rol.DateFrom,
                    DateTo = r.Rol.DateTo,
                    PNetSystemId = r.Rol.PNetSystemId
                })
                .ToList();

            return ResultResponse<RolesByProfileDto>.Ok(new RolesByProfileDto
            {
                Roles = roles
            });
        }
    }
}