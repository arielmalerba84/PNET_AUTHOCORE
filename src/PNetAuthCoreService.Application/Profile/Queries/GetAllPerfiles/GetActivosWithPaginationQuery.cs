using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Profile.Queries.GetAllPerfiles
{
    public record GetActivosWithPaginationQuery : IRequest<PaginatedList<PerfilDto>>
    {

        [Required]
        public int PageNumber { get; init; } = 1;
        [Required]
        public int PageSize { get; init; } = 10;
    }

    public class GetActivosWithPaginationQueryHandler : IRequestHandler<GetActivosWithPaginationQuery, PaginatedList<PerfilDto>>
    {
        private readonly IPerfilRepository _perfilRepository;

        public GetActivosWithPaginationQueryHandler(IPerfilRepository perfilRepository)
        {
            _perfilRepository = perfilRepository;
        }

        public async Task<PaginatedList<PerfilDto>> Handle(GetActivosWithPaginationQuery request, CancellationToken cancellationToken)
        {
<<<<<<< HEAD
            //var allPefiles = await _perfilRepository.GetAllByAsync(x => x.IsEnabled == true);

           var allPefiles = await _perfilRepository.GetAllAsync();
=======
            var allPefiles = await _perfilRepository.GetAllAsync();
>>>>>>> develop

            return MapAndPaginatedlist(allPefiles, request.PageNumber, request.PageSize);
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