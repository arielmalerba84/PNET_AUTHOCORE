using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.ProfileRol.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.ProfileRol.Queries
{
    public class GetRolesByProfileIdQuery : IRequest<ResultResponse<GetRolesByProfileDto>>
    {
        public int ProfileId { get; set; }
    }

    public class GetRolesByProfileIdQueryHandler : IRequestHandler<GetRolesByProfileIdQuery, ResultResponse<GetRolesByProfileDto>>
    {
        private readonly IProfileRoleRepository _profileRoleRepository;

        public GetRolesByProfileIdQueryHandler(IProfileRoleRepository profileRoleRepository)
        {
            _profileRoleRepository = profileRoleRepository;
        }

        public async Task<ResultResponse<GetRolesByProfileDto>> Handle(GetRolesByProfileIdQuery request, CancellationToken cancellationToken)
        {
            var relaciones = await _profileRoleRepository.GetRolesbyProfileIdAsync(request.ProfileId);

           

            var perfil = relaciones.First().Perfil.Adapt<PerfilResumenDto>();
            perfil.Roles = relaciones.Select(r => r.Rol.Adapt<RolResumenDto>()).ToList(); // ← roles embebidos

            var dto = new GetRolesByProfileDto
            {
                Perfil = perfil,
             
            };

            return ResultResponse<GetRolesByProfileDto>.Ok(dto);
        }
    }
}
