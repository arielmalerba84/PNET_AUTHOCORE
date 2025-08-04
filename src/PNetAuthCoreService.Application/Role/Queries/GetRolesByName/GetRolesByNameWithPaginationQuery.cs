using Mapster;
using PNet.Framework.Aplication.Common.Enums;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Domain.Constants;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using PNetAuthCoreService.Application.Profile.Queries.GetPerfilesByName;

namespace PNetAuthCoreService.Application.Role.Queries.GetRolByName
{
    public record GetPefilesByNameWithPaginationQuery : IRequest<PaginatedList<RolDto>>
    {
        public string Search { get; init; } = string.Empty;
        [Required]
        public int PageNumber { get; init; } = 1;
        [Required]
        public int PageSize { get; init; } = 10;
    }

    public class GetRolByNameWithPaginationQueryHandler : IRequestHandler<GetPefilesByNameWithPaginationQuery, PaginatedList<RolDto>>
    {
        private readonly IRolRepository _rolRepository;
        private readonly IUnitOfWork _unitOfWork;

        public GetRolByNameWithPaginationQueryHandler(IRolRepository rolRepository, IUnitOfWork unitOfWork)
        {
            _rolRepository = rolRepository;
            _unitOfWork = unitOfWork;
        }



        public async Task<PaginatedList<RolDto>> Handle(GetPefilesByNameWithPaginationQuery request, CancellationToken cancellationToken)
        {
            var queryable = _rolRepository.GetAllQueryableByName(request.Search);

            // Materializamos sincrónicamente la lista (para evitar problemas con ToListAsync en mocks)
            var list = queryable.ToList();

            var totalCount = list.Count;

            var items = list
                .OrderBy(r => r.Name)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(r => r.Adapt<RolDto>())
                .ToList();

            // Como no hay await real, devolvemos Task.FromResult para cumplir async signature
            return await Task.FromResult(new PaginatedList<RolDto>(items, totalCount, request.PageNumber, request.PageSize));
        }

        public static implicit operator GetRolByNameWithPaginationQueryHandler(GetPerfilesByNameWithPaginationHandler v)
        {
            throw new NotImplementedException();
        }
    }
}
