using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.AuthCore.Dto;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PnetSystems.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.PnetSystems.Queries.GetSystemsWithPagination
{
    public record GetSystemsWithPagination : IRequest<PaginatedList<PnetSystemsDto>>
    {
        public string Search { get; init; } = string.Empty;
        [Required]
        public int PageNumber { get; init; } = 1;
        [Required]
        public int PageSize { get; init; } = 10;
    }

    public class GetSystemsWithPaginationQueryHandler : IRequestHandler<GetSystemsWithPagination, PaginatedList<PnetSystemsDto>>
    {
        private readonly IPnetSystemRepository _pnetsystemRepository;

        public GetSystemsWithPaginationQueryHandler(IPnetSystemRepository pnetsystemRepository)
        {
            _pnetsystemRepository = pnetsystemRepository;
        }

        public async Task<PaginatedList<PnetSystemsDto>> Handle(GetSystemsWithPagination request, CancellationToken cancellationToken)
        {


            var query = _pnetsystemRepository.GetSystemQuery(asTracking: false)
                                .ProjectToType<PnetSystemsDto>();


            return await PaginatedList<PnetSystemsDto>.CreateAsync(
                    query.OrderBy(x => x.Name),
                request.PageNumber,
                request.PageSize);
        }
    }
}
