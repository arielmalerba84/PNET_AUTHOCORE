using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Commands.ValidateToken
{
    public record ValidateTokenCommand : IRequest<ResultResponse<ValidateTokenResponseDto>>
    {
        public string Token {  get; init; } = string.Empty; 
    }

    public class ValidateTokenCommandHandler : IRequestHandler<ValidateTokenCommand, ResultResponse<ValidateTokenResponseDto>>
    {
        private readonly ISecmanApiClient _secmanApiClient;

        public ValidateTokenCommandHandler(ISecmanApiClient secmanApiClient)
        {
            _secmanApiClient = secmanApiClient;
        }

        public Task<ResultResponse<ValidateTokenResponseDto>> Handle(ValidateTokenCommand command, CancellationToken cancellationToken)
        {
           return _secmanApiClient.ValidateTokenAsync(command);
        }
    }
}
