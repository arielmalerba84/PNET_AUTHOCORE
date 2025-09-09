using Mapster;
using Microsoft.AspNetCore.Razor.Hosting;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PNetSystems.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.PNetSystems.Queries.GetByNameAsync
{
    public record GetByNameAsync : IRequest<ResultResponse<IList<PNetSystemsDto>>>
    {

        //[Required]
        //public int AreaId { get; init; }
        [Required]
        public string Name { get; set; } = string.Empty;
    }


    public class GetByNameAsynQueryHandler : IRequestHandler<GetByNameAsync, ResultResponse<IList<PNetSystemsDto>>>
    {
        private readonly IPNetSystemRepository _repo;

        public GetByNameAsynQueryHandler(IPNetSystemRepository repo)
        { 
        _repo = repo;
        }
        public async Task<ResultResponse<IList<PNetSystemsDto>>> Handle(GetByNameAsync request, CancellationToken cancellationToken)
        {

            var systems = await _repo.GetByNameAsync(request.Name);

            var dtos = systems.Adapt<IList<PNetSystemsDto>>();

            return ResultResponse<IList<PNetSystemsDto>>.Ok(dtos);

        }
    }
}
