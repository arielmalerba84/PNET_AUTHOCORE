using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Commands.Logout
{
    public record LogoutCommand : IRequest<ResultResponse<LogoutResponseDto>>
    {
        public string token {  get; init; } = string.Empty;
    }

    public class logoutCommandHandler : IRequestHandler<LogoutCommand, ResultResponse<LogoutResponseDto>> 
    { 
        private readonly ISecmanApiClient _secmanApiClient;

        public logoutCommandHandler(ISecmanApiClient secmanApiClient)
        {
            _secmanApiClient = secmanApiClient;
        }

        public async Task<ResultResponse<LogoutResponseDto>> Handle(LogoutCommand command, CancellationToken cancellationToken)
        {
           return await _secmanApiClient.LogoutAsync(command);
        }
    }
}
