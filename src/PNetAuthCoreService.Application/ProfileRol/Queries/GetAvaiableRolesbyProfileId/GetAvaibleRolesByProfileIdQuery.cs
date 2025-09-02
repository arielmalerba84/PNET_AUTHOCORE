using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Common.Mappings;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.ProfileRol.Dto;
using PNetAuthCoreService.Application.Security.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.ProfileRol.Queries.GetAvaiableRolesbyProfileId
{
    public record GetAvaibleRolesByProfileIdQuery : IRequest<ResultResponse<AvailableRolesByPerfilDto>>
    {
        public int SystemId { get; set; }
        public int ProfileId { get; set; }
    }

    public class GetAvaibleRolesByProfileIdQueryHandler : IRequestHandler<GetAvaibleRolesByProfileIdQuery, ResultResponse<AvailableRolesByPerfilDto>>
    {
       // private readonly IPerfilRepository _perfilRepository;
        private readonly IProfileRoleRepository _profileRoleRepository;

        public GetAvaibleRolesByProfileIdQueryHandler(/*IPerfilRepository perfilRepository,*/ IProfileRoleRepository profileRoleRepository)
        {
           //_perfilRepository = perfilRepository;
            _profileRoleRepository = profileRoleRepository;
        }

        public async Task<ResultResponse<AvailableRolesByPerfilDto>> Handle(GetAvaibleRolesByProfileIdQuery request, CancellationToken cancellationToken)
        {
            var roles = await _profileRoleRepository.GetAvailableRolesbyProfileIdAsync(
        request.SystemId, request.ProfileId);


            var dto = roles.Adapt<AvailableRolesByPerfilDto>();
           
            return ResultResponse<AvailableRolesByPerfilDto>.Ok(dto);
        }

       
    }
}