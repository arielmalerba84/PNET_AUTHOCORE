using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PNetSystems.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.PNetSystems.Queries.GetSystemsWithPagination
{
    public record GetSystemsWithPagination : IRequest<PaginatedList<PNetSystemsDto>>
    {
        public string Search { get; init; } = string.Empty;
        [Required]
        public int PageNumber { get; init; } = 1;
        [Required]
        public int PageSize { get; init; } = 10;
    }

    public class GetSystemsWithPaginationQueryHandler : IRequestHandler<GetSystemsWithPagination, PaginatedList<PNetSystemsDto>>
    {
        private readonly IPNetSystemRepository _pnetsystemRepository;

        public GetSystemsWithPaginationQueryHandler(IPNetSystemRepository pnetsystemRepository)
        {
            _pnetsystemRepository = pnetsystemRepository;
        }

        public async Task<PaginatedList<PNetSystemsDto>> Handle(GetSystemsWithPagination request, CancellationToken cancellationToken)
        {


            var query = _pnetsystemRepository.GetSystemQuery(asTracking: false)
                                .ProjectToType<PNetSystemsDto>();


            return await PaginatedList<PNetSystemsDto>.CreateAsync(
                    query.OrderBy(x => x.Name),
                request.PageNumber,
                request.PageSize);
        }
    }
}
