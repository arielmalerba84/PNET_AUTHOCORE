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

namespace PNetAuthCoreService.Application.PnetSystems.Queries.GetFilteredList
{
  public  record  GetFilteredList : IRequest<PaginatedList<PnetSystemsDto>>
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public int PageNumber { get; set; }

        [Required]
        public int PageSize { get; set; }
    }


    public class GetFilteredListQueryHandler : IRequestHandler<GetFilteredList, PaginatedList<PnetSystemsDto>>
    {

        private readonly IPnetSystemRepository _repo;

        public GetFilteredListQueryHandler(IPnetSystemRepository repo)
        {
            _repo = repo;
        }


        async Task<PaginatedList<PnetSystemsDto>> IRequestHandler<GetFilteredList, PaginatedList<PnetSystemsDto>>.Handle(GetFilteredList request, CancellationToken cancellationToken)
        {
            var systems = await _repo.GetByNameAsync(request.Name);

            var paginatedSystems = await _repo.GetFilteredList(
            request.Name,
            request.PageNumber,
            request.PageSize);



            var systemDtos = paginatedSystems.Items.Adapt<List<PnetSystemsDto>>();


            var paginatedResult = new PaginatedList<PnetSystemsDto>(
            systemDtos,
            paginatedSystems.TotalCount,
            paginatedSystems.PageNumber,
            paginatedSystems.TotalPages);

            return paginatedResult;
        }
    }
}
