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

namespace PNetAuthCoreService.Application.PnetSystems.Queries.GetOneSystem
{
    public record GetOneSystem : IRequest<ResultResponse<PnetSystemsDto>>
    {
        [Required]
        public int SystemId { get; init; }

    }

    public class GetOneSystemQueryHandler : IRequestHandler<GetOneSystem, ResultResponse<PnetSystemsDto>>
    {
        private readonly IPnetSystemRepository _pnetsystemRepository;

        public GetOneSystemQueryHandler(IPnetSystemRepository pnetsystemRepository)
        {
            _pnetsystemRepository = pnetsystemRepository;
        }

        public async Task<ResultResponse<PnetSystemsDto>> Handle(GetOneSystem request, CancellationToken cancellationToken)
        {

            var result = await _pnetsystemRepository.GetByIdAsync(request.SystemId);

            return result.Adapt<PnetSystemsDto>();
        }
    }
}
