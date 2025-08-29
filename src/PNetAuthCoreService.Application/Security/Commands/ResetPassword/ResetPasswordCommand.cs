using MediatR;
using Newtonsoft.Json;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Dto;
using System.Threading;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Commands.ResetPassword
{
    public record ResetPasswordCommand : IRequest<ResultResponse<ResetPasswordResponseDto>>
    {
        [JsonProperty("email")]
        public string Email { get; set; } = string.Empty;

        [JsonProperty("new_password")]
        public string Password { get; set; } = string.Empty;

        [JsonProperty("token")]
        public string Token { get; set; } = string.Empty;
    }

    public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, ResultResponse<ResetPasswordResponseDto>>
    {
        private readonly ISecmanApiClient _secmanApiClient;

        public ResetPasswordCommandHandler(ISecmanApiClient secmanApiClient)
        {
            _secmanApiClient = secmanApiClient;
        }

        public async Task<ResultResponse<ResetPasswordResponseDto>> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            return await _secmanApiClient.ResetPasswordAsync(request);
        }
    }
}
