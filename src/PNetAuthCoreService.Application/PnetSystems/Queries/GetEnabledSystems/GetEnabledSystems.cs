using Mapster;
using PNet.Framework.Aplication.Common.Models;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PNetSystems.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace PNetAuthCoreService.Application.PNetSystems.Queries.GetEnabledSystems
{


    public record GetEnabledSystems : IRequest<ResultResponse<IList<LookupDto>>>
    {
        [Required]
        public bool IsEnabled { get; set; }

    }

    public class GetEnabledSystemsQueryHandler : IRequestHandler<GetEnabledSystems, ResultResponse<IList<LookupDto>>>
    {
        private readonly IPNetSystemRepository _pnetsystemRepository;

        public GetEnabledSystemsQueryHandler(IPNetSystemRepository pnetsystemRepository)
        {
            _pnetsystemRepository = pnetsystemRepository;
        }

        public async Task<ResultResponse<IList<LookupDto>>> Handle(GetEnabledSystems request, CancellationToken cancellationToken)
        {
            var systems = await _pnetsystemRepository.GetEnabledAsync(request.IsEnabled);

            if (systems == null)
            {
                systems = new List<LookupDto>();
            }

            return ResultResponse<IList<LookupDto>>.Ok(systems);

        }
    }
}
