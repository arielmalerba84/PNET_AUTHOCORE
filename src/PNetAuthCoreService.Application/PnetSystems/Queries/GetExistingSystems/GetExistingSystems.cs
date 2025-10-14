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

namespace PNetAuthCoreService.Application.PNetSystems.Queries.GetExistingSystems
{
    public record GetExistingSystems : IRequest<ResultResponse<IList<PNetSystemsDto>>>

    {

        //[Required]
        //public int AreaId { get; init; }
        [Required]
        public bool IsDeleted { get; set; }


    }

    public class GetExistingSystemQueryHandler : IRequestHandler<GetExistingSystems, ResultResponse<IList<PNetSystemsDto>>>
    {

        private readonly IPNetSystemRepository _repo;

        public GetExistingSystemQueryHandler(IPNetSystemRepository repo)
        {  
        _repo = repo;
        }

        public async Task<ResultResponse<IList<PNetSystemsDto>>> Handle(GetExistingSystems request, CancellationToken cancellationToken)
        {
            var systems = await _repo.GetExistingAsync(request.IsDeleted);

            var dtos = systems.Adapt<IList<PNetSystemsDto>>();

            return ResultResponse<IList<PNetSystemsDto>>.Ok(dtos);
        }
    }
}
