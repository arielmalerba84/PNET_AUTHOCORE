using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Commands.DeleteUser
{
    public record DeleteUserCommand : IRequest<ResultResponse<DeleteUserResponseDto>>
    {
        public string Email { get; init; } = string.Empty;
    }

    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, ResultResponse<DeleteUserResponseDto>>
    {
        private readonly ISecmanApiClient _secmanApiClient;

        public DeleteUserCommandHandler(ISecmanApiClient secmanApiClient)
        {
            _secmanApiClient = secmanApiClient;
        }

        public async Task<ResultResponse<DeleteUserResponseDto>> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            return await _secmanApiClient.DeleteUserAsync(request);
        }
    }
}


