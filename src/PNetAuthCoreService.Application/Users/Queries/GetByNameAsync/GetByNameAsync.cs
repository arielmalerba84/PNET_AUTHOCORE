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

namespace PNetAuthCoreService.Application.Users.Queries.GetByNameAsync
{
    public record GetByNameUser : IRequest<ResultResponse<IList<UserDto>>>
    {
        [Required]
        public string UserName { get; set; } = string.Empty;

    }

    public class GetByNameAsyncQueryHandler : IRequestHandler<GetByNameUser, ResultResponse<IList<UserDto>>>
    {
        private readonly IUserRepository _repo;

        public GetByNameAsyncQueryHandler(IUserRepository repo)
        {
            _repo = repo;
        }
        public async Task<ResultResponse<IList<UserDto>>> Handle(GetByNameUser request, CancellationToken cancellationToken)
        {

            var users = await _repo.GetByNameAsync(request.UserName);

            var dtos = users.Adapt<IList<UserDto>>();

            return ResultResponse<IList<UserDto>>.Ok(dtos);

        }
    }
}
