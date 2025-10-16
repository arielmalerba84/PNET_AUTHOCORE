using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Queries.GetOneUser
{
    public record GetOneUserQuery : IRequest<ResultResponse<UserDto>>
    {

        [Required]
        public int Id { get; set; }

        public int PNetSystemId { get; set; }
    }

    public class GetOneUserQueryHandler : IRequestHandler<GetOneUserQuery, ResultResponse<UserDto>>
    {
        private readonly IUserRepository _repo;

        public GetOneUserQueryHandler(IUserRepository repo)
        {
            _repo = repo;
        }


        public async Task<ResultResponse<UserDto>> Handle(GetOneUserQuery request, CancellationToken cancellationToken)
        {
            var result = await _repo.GetByIdAsync(request.Id);
            var user = await _repo.GetByIdAsync(request.Id);


            var profiles = await _repo.GetUserProfilesAsync(request.Id, request.PNetSystemId);

            var userDto = user.Adapt<UserDto>();
            userDto.Profiles = profiles;
            userDto.ProfilesName = string.Join(", ", profiles.Select(p => p.Name));

            return ResultResponse<UserDto>.Ok(userDto);

           


        }
    }

}
