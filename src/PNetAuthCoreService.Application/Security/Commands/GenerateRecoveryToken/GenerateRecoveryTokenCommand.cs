using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Commands.GenerateRecoveryToken
{
    public record GenerateRecoveryTokenCommand : IRequest<ResultResponse<RecoveryTokenDto>>
    {
        public string Email {  get; init; } = string.Empty;
    }

    public class GenerateRecoveryTokenCommandHandler : IRequestHandler<GenerateRecoveryTokenCommand,ResultResponse<RecoveryTokenDto>>
    {
        private readonly ISecmanApiClient _secmanApiClient;

        public GenerateRecoveryTokenCommandHandler(ISecmanApiClient secmanApiClient)
        {
            _secmanApiClient = secmanApiClient;
        }

        public async Task<ResultResponse<RecoveryTokenDto>> Handle(GenerateRecoveryTokenCommand command, CancellationToken cancellationToken)
        {
           return await _secmanApiClient.RecoveryToken(command);
        }
    }
}
