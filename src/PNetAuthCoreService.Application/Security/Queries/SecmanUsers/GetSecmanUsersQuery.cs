using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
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
        public int PNetSystemId { get; set; }
    }
    
    public class GetSecmanUsersQueryHandler : IRequestHandler<GetSecmanUsersQuery, ResultResponse<List<SecmanUserDto>>>
    {
        private readonly ISecmanApiClient _secmanApiClient;
        private readonly IPNetSystemRepository _pNetSystemRepository;

        public GetSecmanUsersQueryHandler(ISecmanApiClient secmanApiClient, IPNetSystemRepository pNetSystemRepository)
        {
            _secmanApiClient = secmanApiClient;
            _pNetSystemRepository = pNetSystemRepository;
        }

        public async Task<ResultResponse<List<SecmanUserDto>>> Handle(GetSecmanUsersQuery request, CancellationToken cancellationToken)
        {
          var sistema = await  _pNetSystemRepository.GetByIdAsync(request.PNetSystemId);
          return  await  _secmanApiClient.GetSecmanUsers(sistema!.SystemXApiKey);
        }
    }
}
