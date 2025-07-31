using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.AuthCore.Dto;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.AuthCore.Queries.GetOneRole
{
    public record GetOneRolById : IRequest<ResultResponse<RolDto>>
    {
        [Required]
        public int RolId { get; init; }
    }

    public class GetOneRolQueryHandler : IRequestHandler<GetOneRolById, ResultResponse<RolDto>>
    {
        private readonly IRolRepository _RolRepository;

        public GetOneRolQueryHandler(IRolRepository rolRepository)
        {
            _RolRepository = rolRepository;
        }

        public async Task<ResultResponse<RolDto>> Handle(GetOneRolById request, CancellationToken cancellationToken)
        {
          var result = await _RolRepository.GetByIdAsync(request.RolId);

            return result.Adapt<RolDto>();
        }
    }
}
