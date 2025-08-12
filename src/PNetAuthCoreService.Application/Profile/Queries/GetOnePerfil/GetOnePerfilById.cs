using Mapster;
using Microsoft.AspNetCore.Antiforgery;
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

namespace PNetAuthCoreService.Application.Profile.Queries.GetOnePerfil
{
    public record class GetOnePerfilById : IRequest<ResultResponse<PerfilDto>>
    {
        [Required]
        public int ProfileId { get; init; }
    }

    public class GetOneRolByIdQuery : IRequestHandler<GetOnePerfilById, ResultResponse<PerfilDto>>
    {
        private readonly IPerfilRepository _perfilRepository;

        public GetOneRolByIdQuery(IPerfilRepository perfilRepository)
        {
            _perfilRepository = perfilRepository;
        }

        public async Task<ResultResponse<PerfilDto>> Handle(GetOnePerfilById request, CancellationToken cancellationToken)
        {
           var result = await _perfilRepository.GetByIdAsync( request.ProfileId);

            return result.Adapt<PerfilDto>();
        }
    }
}
