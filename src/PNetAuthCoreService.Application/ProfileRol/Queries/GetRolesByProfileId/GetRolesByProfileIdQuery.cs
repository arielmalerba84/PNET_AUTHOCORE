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
            var relaciones = await _profileRoleRepository.GetRolesbyProfileIdAsync(request.ProfileId);

            var dto = MapToDto(relaciones);

            return ResultResponse<RolesByProfileDto>.Ok(dto);
        }

        // método privado para encapsular el mapeo
        private static RolesByProfileDto MapToDto(IEnumerable<PerfilRol> relaciones)
        {
            var perfil = relaciones.First().Perfil.Adapt<PerfilResumenDto>();
            perfil.Roles = relaciones
                .Select(r => r.Rol.Adapt<RolResumenDto>())
                .ToList();

            return new RolesByProfileDto { Perfil = perfil };
        }
    }
}