using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Role.Queries.GetRolByName;
using PNetAuthCoreService.Application.Users.Queries.GetByNameAsync;
using PNetAuthCoreService.Application.UserStates.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.UserStates.Queries.GetUserStates
{
    public record GetUserStatesQuery : IRequest<PaginatedList<UserStatesDto>>
    {


        public string Search { get; set; } = string.Empty;

      

        [Required]
        public int PageNumber { get; set; }

        [Required]
        public int PageSize { get; set; }

    }

    public class GetUserStatesQueryHandler : IRequestHandler<GetUserStatesQuery, PaginatedList<UserStatesDto>>
    {
        private readonly IUserStatesRepository _repo;
        private readonly IUnitOfWork _unitOfWork;

        public GetUserStatesQueryHandler(IUserStatesRepository repo, IUnitOfWork unitOfWork)
        {
            _repo = repo;
            _unitOfWork = unitOfWork;
        }


   
  

        public async Task<PaginatedList<UserStatesDto>> Handle(GetUserStatesQuery request, CancellationToken cancellationToken)
        {
            var queryable = _repo.GetUserStates(request.Search);

           
            var list = await Task.Run(() => queryable.ToList());

            var totalCount = list.Count;

            return MapAndPaginatedlist(list, request.PageNumber, request.PageSize);
        }


        private PaginatedList<UserStatesDto> MapAndPaginatedlist(List<UserState> lista, int pageNumber, int pageSize)
        {
            var totalCount = lista.Count();

            var items = lista
                .OrderBy(r => r.Name)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(r => r.Adapt<UserStatesDto>())
                .ToList();

            return new PaginatedList<UserStatesDto>(items, totalCount, pageNumber, pageSize);
        }


    }
}