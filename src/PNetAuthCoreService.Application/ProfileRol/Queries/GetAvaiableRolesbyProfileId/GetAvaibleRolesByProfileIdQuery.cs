using Mapster;
using PNet.Framework.Aplication.Common.Models;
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
    public record GetAvaibleRolesByProfileIdQuery : IRequest<IList<LookupDto>>
    {
        public int SystemId { get; set; }
        public int ProfileId { get; set; }
    }

    public class GetAvaibleRolesByProfileIdQueryHandler : IRequestHandler<GetAvaibleRolesByProfileIdQuery, IList<LookupDto>>
    {

        private readonly IProfileRoleRepository _profileRoleRepository;

        public GetAvaibleRolesByProfileIdQueryHandler( IProfileRoleRepository profileRoleRepository)
        {
   
            _profileRoleRepository = profileRoleRepository;
        }

        public async Task<IList<LookupDto>> Handle(GetAvaibleRolesByProfileIdQuery request, CancellationToken cancellationToken)
        {
           return await _profileRoleRepository.GetAvailableRolesbyProfileIdAsync(
                request.SystemId, request.ProfileId);


           
        }

       
    }
}