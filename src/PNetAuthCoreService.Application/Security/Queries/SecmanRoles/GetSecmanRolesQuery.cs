using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Queries.SecmanRoles
{
    public record GetSecmanRolesQuery :IRequest<ResultResponse<SecmanRolesData>>
    {
    }

    public class GetSecmanRolesQueryHandler : IRequestHandler<GetSecmanRolesQuery, ResultResponse<SecmanRolesData>>
    {
        private readonly ISecmanApiClient _secmanApiClient;

        public GetSecmanRolesQueryHandler(ISecmanApiClient secmanApiClient)
        {
            _secmanApiClient = secmanApiClient;
        }

        public async Task<ResultResponse<SecmanRolesData>> Handle(GetSecmanRolesQuery request, CancellationToken cancellationToken)
        {
           return await _secmanApiClient.GetSecmanRoles();
        }
    }
}
