using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Profile.Queries.GetPerfilesWithFilters
{
    public class GetPerfilesByFiltersWithPaginationQuery : IRequest<PaginatedList<PerfilDto>>
    {
        public string? Name { get; init; }
        public DateTime? DateFrom { get; init; }
        public DateTime? DateTo { get; init; }
        public int? PNetSystemId { get; init; }
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
    }

    public class GetPerfilesByFiltersWithPaginationQueryHandler
        : IRequestHandler<GetPerfilesByFiltersWithPaginationQuery, PaginatedList<PerfilDto>>
    {
        private readonly IPerfilRepository _perfilRepository;

        public GetPerfilesByFiltersWithPaginationQueryHandler(IPerfilRepository perfilRepository)
        {
            _perfilRepository = perfilRepository;
        }

        public async Task<PaginatedList<PerfilDto>> Handle(
            GetPerfilesByFiltersWithPaginationQuery request,
            CancellationToken cancellationToken)
        {
            // 1️ Construir query con filtros
            var query = _perfilRepository.GetAllPerfilQuery(
                request.Name,
                request.DateFrom,
                request.DateTo,
                request.PNetSystemId
            ).AsNoTracking();

            // 2️ Filtrar perfiles que tengan al menos un rol activo o un usuario asociado
            query = query.Where(perfil =>
                (perfil.PerfilRoles != null && perfil.PerfilRoles.Any(r => !r.IsDeleted)) ||
                (perfil.UserPNetSystemProfiles != null && perfil.UserPNetSystemProfiles.Any())
            );

            // 3️ Contar total antes de paginar
            var totalCount = await query.CountAsync(cancellationToken);

            // 4️ Aplicar orden y paginado
            var items = await query
                .OrderBy(p => p.Name)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(p => p.Adapt<PerfilDto>())
                .ToListAsync(cancellationToken);

            // 5️ Retornar lista paginada
            return new PaginatedList<PerfilDto>(items, totalCount, request.PageNumber, request.PageSize);
        }
    }
}
