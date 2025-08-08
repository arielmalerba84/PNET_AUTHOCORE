using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Queries.Policies
{
    public record GetPoliciesQuery : IRequest<ResultResponse<PoliciesDto>>
    {
    }

    public class GetPoliciesQueryHandler : IRequestHandler<GetPoliciesQuery, ResultResponse<PoliciesDto>>
    {
        private readonly ISecmanApiClient _secmanApiClient;

        public GetPoliciesQueryHandler(ISecmanApiClient secmanApiClient)
        {
            _secmanApiClient = secmanApiClient;
        }

        public async Task<ResultResponse<PoliciesDto>> Handle(GetPoliciesQuery request, CancellationToken cancellationToken)
        {
           return await _secmanApiClient.GetPolicies();
        }
    }


}
