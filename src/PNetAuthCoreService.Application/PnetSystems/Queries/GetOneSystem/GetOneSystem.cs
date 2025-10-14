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

namespace PNetAuthCoreService.Application.PNetSystems.Queries.GetOneSystem
{
    public record GetOneSystem : IRequest<ResultResponse<PNetSystemsDto>>
    {
        [Required]
        public int SystemId { get; init; }

    }

    public class GetOneSystemQueryHandler : IRequestHandler<GetOneSystem, ResultResponse<PNetSystemsDto>>
    {
        private readonly IPNetSystemRepository _pnetsystemRepository;

        public GetOneSystemQueryHandler(IPNetSystemRepository pnetsystemRepository)
        {
            _pnetsystemRepository = pnetsystemRepository;
        }

        public async Task<ResultResponse<PNetSystemsDto>> Handle(GetOneSystem request, CancellationToken cancellationToken)
        {

            var result = await _pnetsystemRepository.GetByIdAsync(request.SystemId);

            return result.Adapt<PNetSystemsDto>();
        }
    }
}
