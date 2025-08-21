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

namespace PNetAuthCoreService.Application.Users.Queries.GetEnabledAsync
{
    public record GetEnabledUser : IRequest<ResultResponse<IList<UserDto>>>
    {

        [Required]
        public bool IsEnabled { get; set; }
    }

    //public class GetEnabledAsyncQueryHandler : IRequestHandler<GetEnabledUser, ResultResponse<IList<UserDto>>>
    //{
    //    private readonly IUserRepository _repo;

    //    public GetEnabledAsyncQueryHandler(IUserRepository repo)
    //    {
    //        _repo = repo;
    //    }


    //    public ResultResponse<IList<UserDto>> Handle(GetEnabledUser request, CancellationToken cancellationToken)
    //    {
    //        //var users = await _repo.GetEnabledAsync(request.IsEnabled);

    //        //var dtos = users.Adapt<IList<UserDto>>();
    //        return null;
    //        //return ResultResponse<IList<UserDto>>.Ok(dtos);
    //    }
    //}


}

