using Newtonsoft.Json;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Commands.Login
{
    public record LoginCommand : IRequest<ResultResponse<LoginResponseDto>>
    {
        [JsonProperty("app_name")]
        public string app_name { get; init; } = string.Empty;

        [JsonProperty("email")]
        public string Email { get; init; } = string.Empty;

        [JsonProperty("password")]
        public string Password { get; init; } = string.Empty;
    }


    public class LoginCommandRequest : IRequestHandler<LoginCommand,ResultResponse<LoginResponseDto>>
    {
        private readonly ISecmanApiClient _secmanApiClient;

        public LoginCommandRequest(ISecmanApiClient secmanApiClient)
        {
            _secmanApiClient = secmanApiClient;
        }

        public async Task<ResultResponse<LoginResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
           return await _secmanApiClient.LoginAsync(request);
        }
    }


}
