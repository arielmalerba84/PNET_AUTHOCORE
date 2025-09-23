using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.UserPNetSystems.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace PNetAuthCoreService.Application.UserPNetSystems.Queries.GetSystemsByUserId
{
    public record GetSystemsByUserIdQuery : IRequest<ResultResponse<List<PnetSystemResumeDto>>> 
    {
        public int UserId { get; set; }

    }

    public class GetSystemsByUserIdQueryHandler : IRequestHandler<GetSystemsByUserIdQuery, ResultResponse<List<PnetSystemResumeDto>>>
    {
        private readonly IUserPNetSystemRepository _userPNetSystemProfileRepository;

        public GetSystemsByUserIdQueryHandler(IUserPNetSystemRepository userPNetSystemProfileRepository)
        {
            _userPNetSystemProfileRepository = userPNetSystemProfileRepository;
        }

        public async Task<ResultResponse<List<PnetSystemResumeDto>>> Handle(GetSystemsByUserIdQuery request, CancellationToken cancellationToken)
        {
          var rst = await  _userPNetSystemProfileRepository.GetActiveSystemsByUserIdAsync(request.UserId);

            return rst.Adapt<List<PnetSystemResumeDto>>();    
        }
    }
}
