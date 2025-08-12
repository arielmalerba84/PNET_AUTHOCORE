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

namespace PNetAuthCoreService.Application.PnetSystems.Queries.GetExistingSystems
{
    public record GetExistingSystems : IRequest<ResultResponse<IList<PnetSystemsDto>>>

    {

        //[Required]
        //public int AreaId { get; init; }
        [Required]
        public bool IsDeleted { get; set; }


    }

    public class GetExistingSystemQueryHandler : IRequestHandler<GetExistingSystems, ResultResponse<IList<PnetSystemsDto>>>
    {

        private readonly IPnetSystemRepository _repo;

        public GetExistingSystemQueryHandler(IPnetSystemRepository repo)
        {  
        _repo = repo;
        }

        public async Task<ResultResponse<IList<PnetSystemsDto>>> Handle(GetExistingSystems request, CancellationToken cancellationToken)
        {
            var systems = await _repo.GetExistingAsync(request.IsDeleted);

            var dtos = systems.Adapt<IList<PnetSystemsDto>>();

            return ResultResponse<IList<PnetSystemsDto>>.Ok(dtos);
        }
    }
}
