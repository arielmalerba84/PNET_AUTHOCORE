using Mapster;
using Microsoft.AspNetCore.Razor.Hosting;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PnetSystems.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.PnetSystems.Queries.GetByNameAsync
{
    public record GetByNameAsync : IRequest<ResultResponse<IList<PnetSystemsDto>>>
    {

        //[Required]
        //public int AreaId { get; init; }
        [Required]
        public string Name { get; set; } = string.Empty;
    }


    public class GetByNameAsynQueryHandler : IRequestHandler<GetByNameAsync, ResultResponse<IList<PnetSystemsDto>>>
    {
        private readonly IPnetSystemRepository _repo;

        public GetByNameAsynQueryHandler(IPnetSystemRepository repo)
        { 
        _repo = repo;
        }
        public async Task<ResultResponse<IList<PnetSystemsDto>>> Handle(GetByNameAsync request, CancellationToken cancellationToken)
        {

            var systems = await _repo.GetByNameAsync(request.Name);

            var dtos = systems.Adapt<IList<PnetSystemsDto>>();

            return ResultResponse<IList<PnetSystemsDto>>.Ok(dtos);

        }
    }
}
