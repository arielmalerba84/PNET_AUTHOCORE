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

namespace PNetAuthCoreService.Application.Users.Queries.GetUserWithPagination
{
    public record GetUserWithPagination : IRequest<PaginatedList<UserDto>>
    {

        public string Search { get; init; } = string.Empty;
        [Required]
        public int PageNumber { get; init; } = 1;
        [Required]
        public int PageSize { get; init; } = 10;
    }

    public class GetUserWithPaginationQueryHandler : IRequestHandler<GetUserWithPagination, PaginatedList<UserDto>>
    {
        private readonly IUserRepository _repo;

    public GetUserWithPaginationQueryHandler(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<PaginatedList<UserDto>> Handle(GetUserWithPagination request, CancellationToken cancellationToken)
        {
            var query = _repo.GetUserQuery(asTracking: false).ProjectToType<UserDto>();

            return await PaginatedList<UserDto>.CreateAsync(
                query.OrderBy(x => x.UserName), request.PageNumber, request.PageSize);
        }
    }
}
