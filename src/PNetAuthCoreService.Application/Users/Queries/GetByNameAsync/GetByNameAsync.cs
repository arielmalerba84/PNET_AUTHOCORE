using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Users.Queries.GetByNameAsync
{
    public record GetByNameUser : IRequest<PaginatedList<UserDto>>
    {
      
        public string UserName { get; set; } = string.Empty;

        public int UserStateId { get; set; }

        public List<int>? PerfilId { get; set; }

        public bool? IsInternal { get; set; }

        [Required]
        public int PageNumber { get; set; } 

             [Required]
        public int PageSize { get; set; } 

    }

    public class GetByNameAsyncQueryHandler : IRequestHandler<GetByNameUser, PaginatedList<UserDto>>
    {
        private readonly IUserRepository _repo;
        private readonly IUnitOfWork _unitOfWork;

        public GetByNameAsyncQueryHandler(IUserRepository repo, IUnitOfWork unitOfWork)
        {
            _repo = repo;
            _unitOfWork = unitOfWork;
        }
        public async Task<PaginatedList<UserDto>> Handle(GetByNameUser request, CancellationToken cancellationToken)
        {

          //  var users = await _repo.GetByNameAsync(request.UserName);
            
            var paginatedSystems = await _repo.GetByNameFilterAsync(
            request.UserName,
            request.UserStateId,
            request.PerfilId,
            request.IsInternal,
            request.PageNumber,
            request.PageSize);

         
            
            var userDtos = paginatedSystems.Items.Adapt<List<UserDto>>();

          
            var paginatedResult = new PaginatedList<UserDto>(
            userDtos,
            paginatedSystems.TotalCount,
            paginatedSystems.PageNumber,
            paginatedSystems.TotalPages);
            
                        return paginatedResult;

        }
    }
}
