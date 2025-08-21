using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Role.Queries.GetRolByName;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace PNetAuthCoreService.Application.Role.Queries.GetAllRoles
{
    public class GetActivosWithPaginationQuery : IRequest<PaginatedList<RolDto>>
    {
       // public string Search { get; init; } = string.Empty;
        [Required]
        public int PageNumber { get; init; } = 1;
        [Required]
        public int PageSize { get; init; } = 10;

        public static implicit operator GetActivosWithPaginationQuery(GetActivosWithPaginationQueryHandler v)
        {
            throw new NotImplementedException();
        }
    }

    public class GetActivosWithPaginationQueryHandler : IRequestHandler<GetActivosWithPaginationQuery, PaginatedList<RolDto>>
    {
        private readonly IRolRepository _rolRepository;
        private readonly IUnitOfWork _unitOfWork;   

        public GetActivosWithPaginationQueryHandler(IRolRepository rolRepository, IUnitOfWork unitOfWork)
        {
            _rolRepository = rolRepository;
            _unitOfWork = unitOfWork;
        }



        public async Task<PaginatedList<RolDto>> Handle(GetActivosWithPaginationQuery request, CancellationToken cancellationToken)
        {

            // Traer todos los roles desde el repositorio
<<<<<<< HEAD
            // var result = await _rolRepository.GetAllByAsync(x => x.IsEnabled == true);
            var result = await _rolRepository.GetAllAsync();
=======
            var result = await _rolRepository.GetAllAsync();

>>>>>>> develop
            var totalCount = result.Count;


            return MapAndPaginatedlist(result.ToList(), request.PageNumber, request.PageSize);
        }


        private PaginatedList<RolDto> MapAndPaginatedlist(List<Rol> lista, int pageNumber, int pageSize)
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
    }
}