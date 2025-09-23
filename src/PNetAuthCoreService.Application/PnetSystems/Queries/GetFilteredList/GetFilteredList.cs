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

namespace PNetAuthCoreService.Application.PNetSystems.Queries.GetFilteredList
{
  public  record  GetFilteredList : IRequest<PaginatedList<PNetSystemsDto>>
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public int PageNumber { get; set; }

        [Required]
        public int PageSize { get; set; }
    }


    public class GetFilteredListQueryHandler : IRequestHandler<GetFilteredList, PaginatedList<PNetSystemsDto>>
    {

        private readonly IPNetSystemRepository _repo;

        public GetFilteredListQueryHandler(IPNetSystemRepository repo)
        {
            _repo = repo;
        }


        public async Task<PaginatedList<PNetSystemsDto>> Handle(GetFilteredList request, CancellationToken cancellationToken)
        {
            var systems = await _repo.GetByNameAsync(request.Name);

            var paginatedSystems = await _repo.GetFilteredList(
            request.Name,
            request.PageNumber,
            request.PageSize);



            var systemDtos = paginatedSystems.Items.Adapt<List<PNetSystemsDto>>();


            var paginatedResult = new PaginatedList<PNetSystemsDto>(
            systemDtos,
            paginatedSystems.TotalCount,
            paginatedSystems.PageNumber,
            paginatedSystems.TotalPages);

            return paginatedResult;
        }
    }
}
