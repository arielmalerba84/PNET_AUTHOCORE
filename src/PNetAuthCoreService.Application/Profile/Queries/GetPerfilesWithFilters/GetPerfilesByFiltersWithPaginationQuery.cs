using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Profile.Queries.GetPerfilesWithFilters
{
    public class GetPerfilesByFiltersWithPaginationQuery : IRequest<PaginatedList<PerfilDto>>
    {
        public string? Name { get; init; }
        public DateTime? DateFrom { get; init; }
        public DateTime? DateTo { get; init; }
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
    }

    public class GetPerfilesByFiltersWithPaginationQueryHandler : IRequestHandler<GetPerfilesByFiltersWithPaginationQuery, PaginatedList<PerfilDto>>
    {
        private readonly IPerfilRepository _perfilRepository;

        public GetPerfilesByFiltersWithPaginationQueryHandler(IPerfilRepository perfilRepository)
        {
            _perfilRepository = perfilRepository;
        }

        public async Task<PaginatedList<PerfilDto>> Handle(GetPerfilesByFiltersWithPaginationQuery request, CancellationToken cancellationToken)
        {
            var queryable = ApplyFilters(
                   _perfilRepository.GetAllQueryable(),
                   request.Name,
                   request.DateFrom,
                   request.DateTo
               );

            var count = await Task.Run(() => queryable.Count());
            var items = await Task.Run(() =>
                queryable
                    .OrderBy(r => r.Name)
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .Select(r => r.Adapt<PerfilDto>())
                    .ToList()
            );

            return MapAndPaginatedlist(queryable.ToList(), request.PageNumber, request.PageSize);
        }

        public PaginatedList<PerfilDto> MapAndPaginatedlist(List<Perfil> lista, int pageNumber, int pageSize)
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

        // Método privado para mantener limpio el Handle
        private IQueryable<Perfil> ApplyFilters(
            IQueryable<Perfil> query,
            string? name,
            DateTime? DateFrom,
            DateTime? DateTo)
        {
            query = query.Where(r => !r.IsDeleted);

            if (!string.IsNullOrWhiteSpace(name) && name.Length >= 5)
            {
                query = query.Where(r => r.Name.Contains(name));
            }

            if (DateFrom.HasValue)
            {
                // Tomamos solo la fecha del parámetro, descartando la hora
                var fromDate = DateFrom.Value.Date; // ej: 2025-07-29 00:00:00

                // Filtramos solo los registros cuya fecha de vigencia coincida exactamente con el día
                query = query.Where(r => r.DateFrom.Date == fromDate);
            }

            if (DateTo.HasValue)
            {
                // Tomamos solo la fecha del parámetro, descartando la hora
                var toDate = DateTo.Value.Date; // ej: 2025-08-18 00:00:00

                // Filtramos solo los registros cuya fecha de vigencia coincida exactamente con el día
                query = query.Where(r => r.DateTo != null && r.DateTo.Value.Date == toDate);
            }


            return query;
        }
    }
}