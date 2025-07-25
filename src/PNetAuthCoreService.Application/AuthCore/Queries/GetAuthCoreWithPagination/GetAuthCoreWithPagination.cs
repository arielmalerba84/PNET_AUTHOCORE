using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Common.Interfaces;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.AuthCore.Dto;
using System.ComponentModel.DataAnnotations;

namespace PNetAuthCoreService.Application.AuthCore.Queries.GetAuthCoreWithPagination;

public record GetAuthCoreWithPagination : IRequest<PaginatedList<MonitorDto>>
{
    public string Search { get; init; } = string.Empty;
    [Required]
    public int PageNumber { get; init; } = 1;
    [Required]
    public int PageSize { get; init; } = 10;
}

public class GetAuthCoreWithPaginationQueryHandler : IRequestHandler<GetAuthCoreWithPagination, PaginatedList<MonitorDto>>
{
    private readonly IProcessItemRepository _processItemRepository;

    public GetAuthCoreWithPaginationQueryHandler(IProcessItemRepository processItemRepository)
    {
        _processItemRepository = processItemRepository;
    }

    public async Task<PaginatedList<MonitorDto>> Handle(GetAuthCoreWithPagination request, CancellationToken cancellationToken)
    {
        var query = _processItemRepository.GetProcessItemQuery(asTracking: false)
                            .ProjectToType<MonitorDto>();


        return await PaginatedList<MonitorDto>.CreateAsync(
                query.OrderBy(x => x.ProcessDescription),
            request.PageNumber,
            request.PageSize);
    }
}
