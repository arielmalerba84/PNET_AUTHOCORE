using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.UserPNetSystems.Queries.GetAllUsersFiltered
{
    public record GetAllUsersFilteredQuery : IRequest<PaginatedList<UserDto>>
    {
        public int? UserId { get; set; }
        public int? PNetSystemId { get; set; }       // opcional
        public int? ProfileId { get; set; }          // opcional
        public string? Search { get; set; }          // opcional (fullname, username o email)
        public bool? IsInternal { get; set; }        // opcional
        public int? UserStateId { get; set; }        // opcional

        [Required]
        public int? PageNumber { get; set; }         // obligatorio (nullable)
        
        [Required]
        public int? PageSize { get; set; }           // obligatorio (nullable)
    }

    public class GetUsersBySystemIdQueryHandler : IRequestHandler<GetAllUsersFilteredQuery, PaginatedList<UserDto>>
    {
        private readonly IUserPNetSystemRepository _userPNetSystemRepository;

        public GetUsersBySystemIdQueryHandler(IUserPNetSystemRepository userPNetSystemRepository)
        {
            _userPNetSystemRepository = userPNetSystemRepository;
        }

        public async Task<PaginatedList<UserDto>> Handle(GetAllUsersFilteredQuery request, CancellationToken cancellationToken)
        {
            var query = _userPNetSystemRepository
                .GetUsersFilteredQueryable(
                    request.UserId,
                    request.PNetSystemId,
                    request.ProfileId,
                    request.Search,
                    request.IsInternal,
                    request.UserStateId)
                .OrderBy(u => u.Email);

            var paginated = await PaginatedList<User>.CreateAsync(
                query,
                request.PageNumber!.Value,
                request.PageSize!.Value
            );

            var items = paginated.Items.Adapt<List<UserDto>>();

            return new PaginatedList<UserDto>(
                items,
                paginated.TotalCount,
                request.PageNumber.Value,
                request.PageSize.Value
            );
        }
    }
}
