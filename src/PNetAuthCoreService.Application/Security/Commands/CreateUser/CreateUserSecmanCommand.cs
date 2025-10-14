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
    public record CreateUserSecmanCommand() : IRequest<ResultResponse<SecmanCreateUserResponseDto>>
    {
       [JsonProperty("email")]
        public string email { get; init; } = string.Empty;

       [JsonProperty("fullname")]
        public string fullname { get; init; } = string.Empty;

        [JsonProperty("password")]
        public string password { get; init; } = string.Empty;

        [JsonProperty("status_id")]
        public int status_id { get; init; }

        [JsonProperty("organization_id")]
        public int organization_id { get; init; }

        [JsonProperty("comment")]
        public string comment { get; init; } = string.Empty;

        [JsonProperty("send_password_by_email")]
        public int sendPasswordByEmail { get; init; }

        [JsonProperty("is_internal")]
        public bool is_internal { get; init; }
        public string SystemXApiKey { get; init; }  = string.Empty ;

        [JsonProperty("roles")]
        public List<SecmanRol> roles { get; init; } = new();
    }

    public class CreateUserCommandHandler : IRequestHandler<CreateUserSecmanCommand, ResultResponse<SecmanCreateUserResponseDto>>
    {
        private readonly ISecmanApiClient _secmanApiClient;

        public CreateUserCommandHandler(ISecmanApiClient secmanApiClient)
        {
            _secmanApiClient = secmanApiClient;
        }

        public async Task<ResultResponse<SecmanCreateUserResponseDto>> Handle(CreateUserSecmanCommand command, CancellationToken cancellationToken)
        {
           return await  _secmanApiClient.CreateUser(command);

        }
    }
}
