using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetauthCoreService.Application.Common.Interfaces;
using PNetauthCoreService.Application.Interfaces.Repositories;
using PNetauthCoreService.Application.authCore.Dto;
using System.ComponentModel.DataAnnotations;

namespace PNetauthCoreService.Application.authCore.Queries.GetOneMonitor;

public record GetOneProcess : IRequest<ResultResponse<MonitorDto>>
{
    [Required]
    public int Id { get; init; } 

}

public class GetOneProcessQueryHandler : IRequestHandler<GetOneProcess, ResultResponse<MonitorDto>>
{
    private readonly IProcessItemRepository _processItemRepository;

    public GetOneProcessQueryHandler(IProcessItemRepository processItemRepository)
    {
        _processItemRepository = processItemRepository;
    }

    public async Task<ResultResponse<MonitorDto>> Handle(GetOneProcess request, CancellationToken cancellationToken)
    {

        var result = await _processItemRepository.GetByIdAsync(request.Id);

        return result.Adapt<MonitorDto>();
    }
}
