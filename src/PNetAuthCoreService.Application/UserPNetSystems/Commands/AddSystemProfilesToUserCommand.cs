using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.UsersPNetSystems.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace PNetAuthCoreService.Application.UserPNetSystems.Commands
{
    public record AddSystemProfilesToUserCommand : IRequest<ResultResponse<UserSystemProfilesDto>>
    {
        public int PNetSystemId { get; set; }
        public int UserId { get; set; }
        public List<int> ProfileId { get; set; } = [];
    }

    public class AddSystemProfilesToUserCommandHandler : IRequestHandler<AddSystemProfilesToUserCommand, ResultResponse<UserSystemProfilesDto>>
    {
        private readonly IUserPNetSystemRepository _userPNetSystemRepository;

        public AddSystemProfilesToUserCommandHandler(IUserPNetSystemRepository userPNetSystemRepository)
        {
            _userPNetSystemRepository = userPNetSystemRepository;
        }

        public async Task<ResultResponse<UserSystemProfilesDto>> Handle(AddSystemProfilesToUserCommand request, CancellationToken cancellationToken)
        {
          var UserSystem = await _userPNetSystemRepository.AddUserSystemWithProfilesAsync(request.UserId, request.PNetSystemId, request.ProfileId);
            return UserSystem.Adapt<UserSystemProfilesDto>();
            

        }
    }
}
