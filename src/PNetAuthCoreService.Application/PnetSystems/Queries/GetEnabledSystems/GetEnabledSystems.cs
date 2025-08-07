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


    public record GetEnabledSystems : IRequest<ResultResponse<IList<PnetSystemsDto>>>
    {
        //[Required]
        //public int Id { get; init; }
        [Required]
        public bool IsEnabled { get; set; }

    }

    public class GetEnabledSystemsQueryHandler : IRequestHandler<GetEnabledSystems, ResultResponse<IList<PnetSystemsDto>>>
    {
        private readonly IPnetSystemRepository _pnetsystemRepository;

        public GetEnabledSystemsQueryHandler(IPnetSystemRepository pnetsystemRepository)
        {
            _pnetsystemRepository = pnetsystemRepository;
        }

        public async Task<ResultResponse<IList<PnetSystemsDto>>> Handle(GetEnabledSystems request, CancellationToken cancellationToken)
        {
            var systems = await _pnetsystemRepository.GetEnabledAsync(request.IsEnabled);

            var dtos = systems.Adapt<IList<PnetSystemsDto>>();

            return ResultResponse<IList<PnetSystemsDto>>.Ok(dtos);
           
        }
    }
}
