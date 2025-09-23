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
    public record GetAllWithPaginationQuery : IRequest<PaginatedList<PerfilDto>>
    {
        public string? Name { get; init; }
        public DateTime? DateFrom { get; init; }
        public DateTime? DateTo { get; init; }
        public int? PNetSystemId { get; init; }

        [Required]
        public int PageNumber { get; init; } = 1;
        [Required]
        public int PageSize { get; init; } = 10;
    }

    public class GetActivosWithPaginationQueryHandler : IRequestHandler<GetAllWithPaginationQuery, PaginatedList<PerfilDto>>
    {
        private readonly IPerfilRepository _perfilRepository;
        private readonly IProfileRoleRepository _profileRoleRepository;
        private readonly IUserPNetSystemRepository _userPNetSystemRepository;

        public GetActivosWithPaginationQueryHandler(IPerfilRepository perfilRepository, IProfileRoleRepository profileRoleRepository, IUserPNetSystemRepository userPNetSystemRepository)
        {
            _perfilRepository = perfilRepository;
            _profileRoleRepository = profileRoleRepository;
            _userPNetSystemRepository = userPNetSystemRepository;
        }

        public async Task<PaginatedList<PerfilDto>> Handle(GetAllWithPaginationQuery request, CancellationToken cancellationToken)
        {
            // Armamos query base
            var query = _perfilRepository.GetAllPerfilQuery(request.Name,request.DateFrom,request.DateTo, request.PNetSystemId).AsNoTracking();

            // Total antes de paginar
            var totalCount = await query.CountAsync(cancellationToken);

            // Aplicamos paginado en BD
            var perfiles = await query
                .OrderBy(p => p.Name)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            foreach (var perfil in perfiles) 
            {
                bool hasRoles = await _profileRoleRepository.GetAllQueryable()
                           .AsNoTracking()
                           .AnyAsync(p=> p.ProfileId == perfil.Id && !perfil.IsDeleted, cancellationToken);

                perfil.IsDeleted = !(hasRoles);

                bool HasUserPnetSystems = await _userPNetSystemRepository.GetAllQueryable()
                                                .AsNoTracking()
                                                .AnyAsync(upsp =>
                                                upsp.UserPNetSystemProfiles!.Any(u => u.ProfileId == perfil.Id), cancellationToken);
                
                perfil.IsDeleted = !(hasRoles || HasUserPnetSystems);
            }

            // Mapeamos a DTO
            var items = perfiles.Adapt<List<PerfilDto>>();

            return new PaginatedList<PerfilDto>(items, totalCount, request.PageNumber, request.PageSize);
        }

    }
}