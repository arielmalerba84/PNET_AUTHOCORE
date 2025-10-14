using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Security.Commands.CreateUser;
using PNetAuthCoreService.Application.Security.Commands.DeleteUser;
using PNetAuthCoreService.Application.Security.Commands.GenerateRecoveryToken;
using PNetAuthCoreService.Application.Security.Commands.Login;
using PNetAuthCoreService.Application.Security.Commands.Logout;
using PNetAuthCoreService.Application.Security.Commands.ResetPassword;
using PNetAuthCoreService.Application.Security.Commands.ValidateToken;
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
        Task<ResultResponse<List<SecmanUserDto>>> GetSecmanUsers(string apikey);
        Task<ResultResponse<SecmanRolesData>> GetSecmanRoles();
        Task<ResultResponse<RecoveryTokenDto>> RecoveryToken(GenerateRecoveryTokenCommand command);
        Task<ResultResponse<SecmanCreateUserResponseDto>> CreateUser(CreateUserSecmanCommand command);
        Task<ResultResponse<DeleteUserResponseDto>> DeleteUserAsync(DeleteUserCommand command);
        Task<ResultResponse<LoginSecmanResponseDto>> LoginAsync(LoginCommand command);
        Task<ResultResponse<ValidateTokenResponseDto>> ValidateTokenAsync(ValidateTokenCommand command);
        Task<ResultResponse<LogoutResponseDto>> LogoutAsync(LogoutCommand command);
        Task<ResultResponse<ResetPasswordResponseDto>> ResetPasswordAsync(ResetPasswordCommand command);

    }
}
