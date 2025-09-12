using Newtonsoft.Json;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Security.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Security.Commands.CreateUser
{
    public record CreateUserCommand() : IRequest<ResultResponse<SecmanCreateUserResponseDto>>
    {
        [JsonProperty("email")]
        public string Email { get; init; } = string.Empty;

        [JsonProperty("fullname")]
        public string FullName { get; init; } = string.Empty;

        [JsonProperty("password")]
        public string Password { get; init; } = string.Empty;

        [JsonProperty("status_id")]
        public int StatusId { get; init; }

        [JsonProperty("organization_id")]
        public int OrganizationId { get; init; }

        [JsonProperty("comment")]
        public string Comment { get; init; } = string.Empty;

        [JsonProperty("send_password_by_email")]
        public int SendPasswordByEmail { get; init; }

        [JsonProperty("is_internal")]
        public bool IsInternal { get; init; }

        [JsonProperty("roles")]
        public List<SecmanRol> Roles { get; init; } = new();
    }

    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, ResultResponse<SecmanCreateUserResponseDto>>
    {
        private readonly ISecmanApiClient _secmanApiClient;

        public CreateUserCommandHandler(ISecmanApiClient secmanApiClient)
        {
            _secmanApiClient = secmanApiClient;
        }

        public async Task<ResultResponse<SecmanCreateUserResponseDto>> Handle(CreateUserCommand command, CancellationToken cancellationToken)
        {
           return await  _secmanApiClient.CreateUser(command);

        }
    }
}
