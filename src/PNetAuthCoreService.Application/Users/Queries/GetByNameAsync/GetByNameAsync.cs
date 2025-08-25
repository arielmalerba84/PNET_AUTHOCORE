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
    public record GetByNameUser : IRequest<PaginatedList<UserDto>>
    {
        [Required]
        public string UserName { get; set; } = string.Empty;

        [Required]
        public int PageNumber { get; set; } 

             [Required]
        public int PageSize { get; set; } 

    }

    public class GetByNameAsyncQueryHandler : IRequestHandler<GetByNameUser, PaginatedList<UserDto>>
    {
        private readonly IUserRepository _repo;

        public GetByNameAsyncQueryHandler(IUserRepository repo)
        {
            _repo = repo;
        }
        public async Task<PaginatedList<UserDto>> Handle(GetByNameUser request, CancellationToken cancellationToken)
        {

            var users = await _repo.GetByNameAsync(request.UserName);
            
            var paginatedSystems = await _repo.GetByNameFilterAsync(
            request.UserName,
            request.PageNumber,
            request.PageSize);

         
            
            var userDtos = paginatedSystems.Items.Adapt<List<UserDto>>();

          
            var paginatedResult = new PaginatedList<UserDto>(
            userDtos,
            paginatedSystems.TotalCount,
            paginatedSystems.PageNumber,
            paginatedSystems.TotalPages);
            
                        return paginatedResult;

        }
    }
}
