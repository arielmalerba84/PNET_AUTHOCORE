using Mapster;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Queries.GeneratePassword
{
    public record GeneratePasswordQuery : IRequest<ResultResponse<GeneratePasswordDto>>
    {
    }

    public class GeneratePasswordQueryHandler : IRequestHandler<GeneratePasswordQuery, ResultResponse<GeneratePasswordDto>>
    {
        private readonly ISecmanApiClient _secmanApiClient;

        public GeneratePasswordQueryHandler(ISecmanApiClient secmanApiClient)
        {
            _secmanApiClient = secmanApiClient;
        }

        public async Task<ResultResponse<GeneratePasswordDto>> Handle(GeneratePasswordQuery request, CancellationToken cancellationToken)
        {
           var result = await _secmanApiClient.GeneratePasswordAsync();

            return result!;
            
        }
    }
}
