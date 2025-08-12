using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Security.Commands;
using PNetAuthCoreService.Application.Security.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Interfaces.Services
{
    public interface ISecmanApiClient
    {
        Task<ResultResponse<GeneratePasswordDto>> GeneratePasswordAsync();
        Task<ResultResponse<HealthCheckDto>> GetHealthCheck();
        Task<ResultResponse<PoliciesDto>> GetPolicies();
        Task<ResultResponse<List<SecmanUserDto>>> GetSecmanUsers();
        Task<ResultResponse<SecmanRolesData>> GetSecmanRoles();
        Task<ResultResponse<RecoveryTokenDto>> RecoveryToken(GenerateRecoveryTokenCommand command);
        Task<ResultResponse<SecmanCreateUserResponseDto>> CreateUser(CreateUserCommand command);
    }
}
