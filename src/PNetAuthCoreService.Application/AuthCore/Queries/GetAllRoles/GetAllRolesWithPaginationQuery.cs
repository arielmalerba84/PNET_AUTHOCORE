using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.AuthCore.Dto;
using PNetAuthCoreService.Application.AuthCore.Queries.GetRolByName;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.AuthCore.Queries.GetAllRoles
{
    public class GetAllRolesWithPaginationQuery : IRequest<PaginatedList<RolDto>>
    {
       // public string Search { get; init; } = string.Empty;
        [Required]
        public int PageNumber { get; init; } = 1;
        [Required]
        public int PageSize { get; init; } = 10;
    }

    public class GetAllRolesWithPaginationQueryHandler : IRequestHandler<GetAllRolesWithPaginationQuery, PaginatedList<RolDto>>
    {
        private readonly IRolRepository _rolRepository;
        private readonly IUnitOfWork _unitOfWork;

        public GetAllRolesWithPaginationQueryHandler(IRolRepository rolRepository, IUnitOfWork unitOfWork)
        {
            _rolRepository = rolRepository;
            _unitOfWork = unitOfWork;
        }



        public async Task<PaginatedList<RolDto>> Handle(GetAllRolesWithPaginationQuery request, CancellationToken cancellationToken)
        {

            // Traer todos los roles desde el repositorio
            var allRoles = await _rolRepository.GetAllAsync(); // IList<Rol>

            var totalCount = allRoles.Count;

            // Paginar y mapear a DTOs
            var pagedList = allRoles
                .OrderBy(r => r.Name)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(r => r.Adapt<RolDto>())
                .ToList();

            return new PaginatedList<RolDto>(pagedList, totalCount, request.PageNumber, request.PageSize);
        }
    }

}
