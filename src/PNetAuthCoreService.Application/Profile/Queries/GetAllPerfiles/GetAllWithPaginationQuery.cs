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
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Runtime.InteropServices.JavaScript.JSType;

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
            // 1 Armamos la query base con filtros de nombre, fechas y sistema
            var query = _perfilRepository
                            .GetAllPerfilQuery(request.Name, request.DateFrom, request.DateTo, request.PNetSystemId)
                            .AsNoTracking();

            // 2️ Filtrar perfiles que tengan al menos un rol activo o un usuario asociado
            //  Usamos propiedades de navegación para que EF Core lo traduzca correctamente a SQL
            query = query.Where(perfil =>
                (perfil.PerfilRoles != null && perfil.PerfilRoles.Any(r => !r.IsDeleted)) // Tiene al menos un rol activo
                ||
                (perfil.UserPNetSystemProfiles != null && perfil.UserPNetSystemProfiles.Any()) // Tiene al menos un usuario asociado
            );

            // 3️ Contar total antes de aplicar paginado
            var totalCount = await query.CountAsync(cancellationToken);

            // 4️ Aplicar paginado
            var perfiles = await query
                .OrderBy(p => p.Name)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            // 5️ Mapear a DTO
            var items = perfiles.Adapt<List<PerfilDto>>();

            // 6️ Retornar resultado paginado
            return new PaginatedList<PerfilDto>(items, totalCount, request.PageNumber, request.PageSize);
        }

        }

    }
