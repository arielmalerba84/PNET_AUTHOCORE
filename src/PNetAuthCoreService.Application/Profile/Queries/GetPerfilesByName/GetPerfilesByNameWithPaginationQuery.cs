using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Domain.Entities;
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

            return MapAndPaginatedlist(query.ToList(), request.PageNumber, request.PageSize);
        }


        private PaginatedList<PerfilDto> MapAndPaginatedlist(IEnumerable<Perfil> lista, int pageNumber, int pageSize)
        {
            var totalCount = lista.Count();

            var items = lista
                .OrderBy(r => r.Name)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(r => r.Adapt<PerfilDto>())
                .ToList();

            return new PaginatedList<PerfilDto>(items, totalCount, pageNumber, pageSize);
        }
    }
}