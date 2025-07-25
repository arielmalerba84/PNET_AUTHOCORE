using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetauthCoreService.Application.Common.Interfaces;
using PNetauthCoreService.Application.Interfaces.Repositories;
using PNetauthCoreService.Application.authCore.Dto;
using System.ComponentModel.DataAnnotations;

namespace PNetauthCoreService.Application.authCore.Queries.GetauthCoreWithPagination;

public record GetauthCoreWithPagination : IRequest<PaginatedList<MonitorDto>>
{
    public string Search { get; init; } = string.Empty;
    [Required]
    public int PageNumber { get; init; } = 1;
    [Required]
    public int PageSize { get; init; } = 10;
}

public class GetauthCoreWithPaginationQueryHandler : IRequestHandler<GetauthCoreWithPagination, PaginatedList<MonitorDto>>
{
    private readonly IProcessItemRepository _processItemRepository;

    public GetauthCoreWithPaginationQueryHandler(IProcessItemRepository processItemRepository)
    {
        _processItemRepository = processItemRepository;
    }

    public async Task<PaginatedList<MonitorDto>> Handle(GetauthCoreWithPagination request, CancellationToken cancellationToken)
    {
        var query = _processItemRepository.GetProcessItemQuery(asTracking: false)
                            .ProjectToType<MonitorDto>();


        return await PaginatedList<MonitorDto>.CreateAsync(
                query.OrderBy(x => x.ProcessDescription),
            request.PageNumber,
            request.PageSize);
    }
}
