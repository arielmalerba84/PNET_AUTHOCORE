using Mapster;
using PNet.Framework.Aplication.Common.Models;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.ProfileRol.Dto;
using PNetAuthCoreService.Application.UserPNetSystems.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.UserPNetSystems.Queries.GetAvailableProfilesForUser
{
    public record GetAvailableProfilesForUserQuery : IRequest<ResultResponse<List<LookupDto>>>
    {
        public int UserId { get; set; }
        public int PNetSystemId { get; set; }
    }
    public class GetAvailableProfilesForUserQueryHandler : IRequestHandler<GetAvailableProfilesForUserQuery, ResultResponse<List<LookupDto>>>
    {
        private readonly IUserPNetSystemRepository _repository;

        public GetAvailableProfilesForUserQueryHandler(IUserPNetSystemRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResultResponse<List<LookupDto>>> Handle(GetAvailableProfilesForUserQuery request,CancellationToken cancellationToken)
        {
            var perfiles = await _repository.GetAvailableProfilesForUserAsync(request.UserId, request.PNetSystemId);
            return perfiles.Adapt<List<LookupDto>>();
        }
    }
}