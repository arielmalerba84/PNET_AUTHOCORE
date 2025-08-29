using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Queries.SecmanUsers
{
    public record GetSecmanUsersQuery : IRequest<ResultResponse<List<SecmanUserDto>>>
    {

    }
    
    public class GetSecmanUsersQueryHandler : IRequestHandler<GetSecmanUsersQuery, ResultResponse<List<SecmanUserDto>>>
    {
        private readonly ISecmanApiClient _secmanApiClient;

        public GetSecmanUsersQueryHandler(ISecmanApiClient secmanApiClient)
        {
            _secmanApiClient = secmanApiClient;
        }

        public async Task<ResultResponse<List<SecmanUserDto>>> Handle(GetSecmanUsersQuery request, CancellationToken cancellationToken)
        {
          return  await  _secmanApiClient.GetSecmanUsers();
        }
    }
}
