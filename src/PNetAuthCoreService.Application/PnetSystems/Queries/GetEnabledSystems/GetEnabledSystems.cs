using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PnetSystems.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace PNetAuthCoreService.Application.PnetSystems.Queries.GetEnabledSystems
{


    public record GetEnabledSystems : IRequest<ResultResponse<PnetSystemsDto>>
    {
        [Required]
        public int Id { get; init; }
        [Required]
        public bool IsEnabled { get; set; }

    }

    public class GetEnabledSystemsQueryHandler : IRequestHandler<GetEnabledSystems, ResultResponse<PnetSystemsDto>>
    {
        private readonly IPnetSystemRepository _pnetsystemRepository;

        public GetEnabledSystemsQueryHandler(IPnetSystemRepository pnetsystemRepository)
        {
            _pnetsystemRepository = pnetsystemRepository;
        }

        public async Task<ResultResponse<PnetSystemsDto>> Handle(GetEnabledSystems request, CancellationToken cancellationToken)
        {
           

            var result = await _pnetsystemRepository.GetEnabledAsync();

            return result.Adapt<PnetSystemsDto>();
        }
    }
}
