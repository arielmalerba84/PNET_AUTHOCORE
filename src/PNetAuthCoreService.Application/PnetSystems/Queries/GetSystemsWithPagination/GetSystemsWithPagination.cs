using Mapster;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PNetSystems.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.PNetSystems.Queries.GetSystemsWithPagination
{
    public record GetSystemsWithPagination : IRequest<PaginatedList<PNetSystemsDto>>
    {
        public string Name { get; init; } = string.Empty;
        public string Code { get; init; } = string.Empty;
        public bool? IsEnabled { get; init; }
        public bool? IsDeleted { get; init; }

        [Required]
        public int PageNumber { get; init; } = 1;
        [Required]
        public int PageSize { get; init; } = 10;
    }

    public class GetSystemsWithPaginationQueryHandler : IRequestHandler<GetSystemsWithPagination, PaginatedList<PNetSystemsDto>>
    {
        private readonly IPNetSystemRepository _pnetsystemRepository;
        private readonly IRolRepository _rolRepository;
        private readonly IPerfilRepository _perfilRepository;

        public GetSystemsWithPaginationQueryHandler(IPNetSystemRepository pnetsystemRepository
            ,IRolRepository rolRepository
            ,IPerfilRepository perfilRepository)
        {
            _pnetsystemRepository = pnetsystemRepository;
            _rolRepository = rolRepository;
            _perfilRepository = perfilRepository;
        }

        public async Task<PaginatedList<PNetSystemsDto>> Handle(GetSystemsWithPagination request, CancellationToken cancellationToken)
        {


            var query =  _pnetsystemRepository.GetAllSystemQuery(request.Name, request.Code, request.IsEnabled,request.IsDeleted);
                

            var result = await PaginatedList<PNetSystemsDto>.CreateAsync(
                    query.OrderBy(x => x.Name),
                request.PageNumber,
                request.PageSize);

            foreach (var s in result.Items)
            {
                bool hasPerfiles = await _perfilRepository.GetAllQueryable()
                            .AsNoTracking()
                            .AnyAsync(u => u.PNetSystemId == s.Id && !u.IsDeleted, cancellationToken);

                bool hasRoles = await _rolRepository.GetAllQueryable()
                                         .AsNoTracking()
                                         .AnyAsync(r => r.PNetSystemId == s.Id && !r.IsDeleted, cancellationToken);

                s.IsDeleted = !(hasPerfiles || hasRoles);
            }

            return result;
        }
    }
}
