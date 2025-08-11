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
    public record GetOneUser : IRequest<ResultResponse<UserDto>>
    {

        [Required]
        public int UserID { get; set; }
    }

    public class GetOneUserQueryHandler : IRequestHandler<GetOneUser, ResultResponse<UserDto>>
    {
        private readonly IUserRepository _repo;

        public GetOneUserQueryHandler(IUserRepository repo)
        {
            _repo = repo;
        }


        public async Task<ResultResponse<UserDto>> Handle(GetOneUser request, CancellationToken cancellationToken)
        {
            var result = await _repo.GetByIdAsync(request.UserID);

            return result.Adapt<UserDto>();

           
        }
    }

}
