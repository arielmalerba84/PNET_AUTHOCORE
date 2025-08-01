using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Application.Role.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Profile.Queries.GetAllPerfiles
{
    public record GetAllPerfilesWithPaginationQuery : IRequest<PaginatedList<PerfilDto>>
    {
        
        [Required]
        public int PageNumber { get; init; } = 1;
        [Required]
        public int PageSize { get; init; } = 10;
    }

    public class GetAllPerfilesWithPaginationQueryHandler : IRequestHandler<GetAllPerfilesWithPaginationQuery, PaginatedList<PerfilDto>>
    {
        private readonly IPerfilRepository _perfilRepository;

        public GetAllPerfilesWithPaginationQueryHandler(IPerfilRepository perfilRepository)
        {
            _perfilRepository = perfilRepository;
        }

        public async Task<PaginatedList<PerfilDto>> Handle(GetAllPerfilesWithPaginationQuery request, CancellationToken cancellationToken)
        {
          var allPefiles = await _perfilRepository.GetAllAsync();
         
          var totalCount =  allPefiles.Count();

            // Paginar y mapear a DTOs
            var items = allPefiles
                .OrderBy(r => r.Name)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(r => r.Adapt<PerfilDto>())
                .ToList();

            return new PaginatedList<PerfilDto>(items, totalCount, request.PageNumber, request.PageSize);
        }
    }
}
