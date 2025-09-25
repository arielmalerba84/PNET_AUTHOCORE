using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.ProfileRol.Dto;
using Mapster;
using MediatR;
using PNet.Framework.Aplication.Common.Models;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.UserPNetSystems.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace PNetAuthCoreService.Application.UserPNetSystems.Queries.GetProfilesByUserId
    {
    public record GetProfilesByUserIdQuery : IRequest<ResultResponse<List<LookupDto>>>
    {
        public int UserId { get; set; }
        public int PNetSystemId { get; set; }

    }


    public class GetProfilesByUserIdQueryHandler: IRequestHandler<GetProfilesByUserIdQuery, ResultResponse<List<LookupDto>>>
        
        {
            private readonly IUserPNetSystemRepository _userPNetSystemRepository;

            public GetProfilesByUserIdQueryHandler(IUserPNetSystemRepository userPNetSystemRepository)
            {
                _userPNetSystemRepository = userPNetSystemRepository;
            }

            public async Task<ResultResponse<List<LookupDto>>> Handle(GetProfilesByUserIdQuery request, CancellationToken cancellationToken)
            {
                var perfiles = await _userPNetSystemRepository.GetActiveProfilesByUserIdAsync(request.UserId, request.PNetSystemId);

                return perfiles.Adapt<List<LookupDto>>();
            }
        }
    }

