using PNet.Framework.Aplication.Common.Models;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Profile.Queries.GetAllPerfiles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Role.Queries.GetAllRoles
{
    public class GetAllRolesWithSelectComboQuery : IRequest<IList<LookupDto>>
    {
        public int? RoleId { get; init; }
        public int? PNetSystemId { get; init; }

    }

    public class GetAllWithSelectComboQueryHandler : IRequestHandler<GetAllRolesWithSelectComboQuery, IList<LookupDto>>
    {
        private readonly IRolRepository _roleRepository;



        public GetAllWithSelectComboQueryHandler(IRolRepository roleRepository)
        {
            _roleRepository = roleRepository;

        }

        public async Task<IList<LookupDto>> Handle(GetAllRolesWithSelectComboQuery request, CancellationToken cancellationToken)
        {
            return await _roleRepository.GetAllWithSelectAsync(request.PNetSystemId, request.RoleId);
        }
    }
}
