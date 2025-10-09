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
    public record GetSystemsByUserIdQuery : IRequest<ResultResponse<List<PNetSystemResumeDto>>> 
    {
        public int UserId { get; set; }

    }

    public class GetSystemsByUserIdQueryHandler : IRequestHandler<GetSystemsByUserIdQuery, ResultResponse<List<PNetSystemResumeDto>>>
    {
        private readonly IUserPNetSystemRepository _userPNetSystemProfileRepository;
        private readonly IPNetSystemRepository _pNetSystemRepository;
        private readonly IUserRepository _userRepository;

        public GetSystemsByUserIdQueryHandler(IUserPNetSystemRepository userPNetSystemProfileRepository, IPNetSystemRepository pNetSystemRepository, IUserRepository userRepository)
        {
            _userPNetSystemProfileRepository = userPNetSystemProfileRepository;
            _pNetSystemRepository = pNetSystemRepository;
            _userRepository = userRepository;
        }

        public async Task<ResultResponse<List<PNetSystemResumeDto>>> Handle(GetSystemsByUserIdQuery request, CancellationToken cancellationToken)
        {
           var user = await _userRepository.GetByIdAsync(request.UserId);

            if(!user!.IsRoot)
            {
                var rst = await _userPNetSystemProfileRepository.GetActiveSystemsByUserIdAsync(request.UserId);
                return rst.Adapt<List<PNetSystemResumeDto>>();
            }
            else
            {
                var rst = await _pNetSystemRepository.GetEnabledAsync(true);
                return rst.Adapt<List<PNetSystemResumeDto>>();
            }

          

           
        }
    }
}
