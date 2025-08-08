using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Role.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Queries.HealthCheck
{
    public record GetHealthCheckQuery : IRequest<ResultResponse<HealthCheckDto>>
    {
    }

    public class GetHealthCheckQueryHandler : IRequestHandler<GetHealthCheckQuery, ResultResponse<HealthCheckDto>>
    {
        private readonly ISecmanApiClient _secmanApiClient;

        public GetHealthCheckQueryHandler(ISecmanApiClient secmanApiClient)
        {
            _secmanApiClient = secmanApiClient;
        }

        public async Task<ResultResponse<HealthCheckDto>> Handle(GetHealthCheckQuery request, CancellationToken cancellationToken)
        {
          return await  _secmanApiClient.GetHealthCheck();

        }
    }
}
