using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace PNetAuthCoreService.Application.Role.Queries.GetRolesByFilters
{
    public record GetRolesByFiltersWithPaginationQuery : IRequest<PaginatedList<RolDto>>
    {
        public string? Name { get; init; }
        public DateTime? DateFrom { get; init; }
        public DateTime? DateTo { get; init; }
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
    }
    public class GetRolesByFiltersWithPaginationQueryHandler : IRequestHandler<GetRolesByFiltersWithPaginationQuery, PaginatedList<RolDto>>
    {
        private readonly IRolRepository _rolRepository;

        public GetRolesByFiltersWithPaginationQueryHandler(IRolRepository rolRepository)
        {
            _rolRepository = rolRepository;
        }

        public async Task<PaginatedList<RolDto>> Handle(GetRolesByFiltersWithPaginationQuery request, CancellationToken cancellationToken)
        {
            var queryable = ApplyFilters(
                _rolRepository.GetAllQueryable(),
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
                    .Select(r => r.Adapt<RolDto>())
                    .ToList()
            );

            return MapAndPaginatedlist(queryable.ToList(),request.PageNumber,request.PageSize);
        }

        public PaginatedList<RolDto> MapAndPaginatedlist(List<Rol> lista, int pageNumber, int pageSize)
        {
            var totalCount = lista.Count();

            var items = lista
                .OrderBy(r => r.Name)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(r => r.Adapt<RolDto>())
                .ToList();

            return new PaginatedList<RolDto>(items, totalCount, pageNumber, pageSize);
        }

        // Método privado para mantener limpio el Handle
        private IQueryable<Rol> ApplyFilters(
            IQueryable<Rol> query,
            string? name,
            DateTime? vigenciaDesde,
            DateTime? vigenciaHasta)
        {
            query = query.Where(r => !r.IsDeleted);

            if (!string.IsNullOrWhiteSpace(name) && name.Length >= 5)
            {
                query = query.Where(r => r.Name.Contains(name));
            }

            if (vigenciaDesde.HasValue)
            {
                query = query.Where(r => r.DateFrom.Date == vigenciaDesde.Value.Date);
            }

            if (vigenciaHasta.HasValue)
            {
                query = query.Where(r => r.DateTo != null && r.DateTo.Value.Date == vigenciaHasta.Value.Date);
            }

            return query;
        }
    }
}