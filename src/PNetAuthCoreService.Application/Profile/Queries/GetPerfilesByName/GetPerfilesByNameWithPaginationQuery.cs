using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Profile.Dto;
using System.ComponentModel.DataAnnotations;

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

        public async Task<PaginatedList<PerfilDto>> Handle(GetPerfilesByNameWithPaginationQuery request, CancellationToken cancellationToken)
        {
            // Sanitizar búsqueda
            var search = request.Search?.Trim() ?? string.Empty;

            // Usar método optimizado del repositorio que devuelva IQueryable
            var query = _perfilRepository.GetAllQueryableByName(search);

            var totalCount = await Task.Run(() => query.Count(), cancellationToken);

            var items = await Task.Run(() =>
                query
                    .OrderBy(p => p.Name)
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .AsEnumerable()
                    .Select(p => p.Adapt<PerfilDto>())
                    .ToList(), cancellationToken);

            return new PaginatedList<PerfilDto>(items, totalCount, request.PageNumber, request.PageSize);



        }
    }
}
