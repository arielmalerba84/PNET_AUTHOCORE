using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Application.Profile.Queries.GetAllPerfiles;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Profile.Queries.GetPerfilesByName
{
    public record GetPerfilesByNameWithPaginationQuery : IRequest<PaginatedList<PerfilDto>>
    {
        public string Search { get; init; } = string.Empty;
        [Required]
        public int PageNumber { get; init; } = 1;
        [Required]
        public int PageSize { get; init; } = 10;


    }
    public class GetPerfilesByNameWithPaginationHandler : IRequestHandler<GetPerfilesByNameWithPaginationQuery, PaginatedList<PerfilDto>>
    {
        private readonly IPerfilRepository _perfilRepository;

        public GetPerfilesByNameWithPaginationHandler(IPerfilRepository perfilRepository)
        {
            _perfilRepository = perfilRepository;
        }

        public async Task<PaginatedList<PerfilDto>> Handle(
            GetPerfilesByNameWithPaginationQuery request,
            CancellationToken cancellationToken)
        {
            var list = await _perfilRepository.GetAllByAsync(x => x.Name.Contains(request.Search));

            var totalCount = list.Count();

            var items = list
                .OrderBy(r => r.Name)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(r => r.Adapt<PerfilDto>())
                .ToList();

            return new PaginatedList<PerfilDto>(items, totalCount, request.PageNumber, request.PageSize);
        }
    }
}