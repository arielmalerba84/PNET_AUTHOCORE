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

namespace PNetAuthCoreService.Application.Users.Queries.GetExistingAsync
{
  
    public record GetExistingUser : IRequest<ResultResponse<IList<UserDto>>>
    {

        [Required]
        public bool IsDeleted { get; set; }
    }

    public class GetExistingAsyncQueryHandler : IRequestHandler<GetExistingUser, ResultResponse<IList<UserDto>>>
    {
        private readonly IUserRepository _repo;

        public GetExistingAsyncQueryHandler(IUserRepository repo)
        {
            _repo = repo;
        }


        public async Task<ResultResponse<IList<UserDto>>> Handle(GetExistingUser request, CancellationToken cancellationToken)
        {
            var users = await _repo.GetExistingAsync(request.IsDeleted);

            var dtos = users.Adapt<IList<UserDto>>();

            return ResultResponse<IList<UserDto>>.Ok(dtos);
        }
    }
}
