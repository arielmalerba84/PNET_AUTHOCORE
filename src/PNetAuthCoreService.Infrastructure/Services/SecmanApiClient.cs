using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using PNet.Framework.Aplication.Common.Enums;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.RestApi;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Security.Commands.CreateUser;
using PNetAuthCoreService.Application.Security.Commands.DeleteUser;
using PNetAuthCoreService.Application.Security.Commands.GenerateRecoveryToken;
using PNetAuthCoreService.Application.Security.Commands.Login;
using PNetAuthCoreService.Application.Security.Commands.Logout;
using PNetAuthCoreService.Application.Security.Commands.ResetPassword;
using PNetAuthCoreService.Application.Security.Commands.ValidateToken;
using PNetAuthCoreService.Application.Security.Dto;
using PNetAuthCoreService.Infrastructure.Data.Configurations.Settings;
using RestSharp;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Error = PNet.Framework.Aplication.Common.Wrappers.Error;

namespace PNetAuthCoreService.Infrastructure.Services
{
    public class SecmanApiClient : ISecmanApiClient
    {
        private readonly IClientRestApi _clientRestApi;
        private readonly SecmanSettings _settings;
        private readonly ILogger<SecmanApiClient> _logger;


        public SecmanApiClient(IClientRestApi clientRestApi, 
                               IOptions<SecmanSettings> options,
                                ILogger<SecmanApiClient> logger)
        {
            _clientRestApi = clientRestApi;
            _settings = options.Value;
            _logger = logger;
        }

        public async Task<ResultResponse<GeneratePasswordDto>> GeneratePasswordAsync()
        {
            var url = $"{_settings.BaseUrl}/api/v1/users/generate_password";

            var parameters = new Dictionary<string, object>
                {
                    { "x-api-key", _settings.ApiKey }
                };


            var dataDto = await _clientRestApi.GetAsync<GeneratePasswordDto>(
                url,
                parameters,
                urlSegmentType: false,
                useKey: true
            );

            return ResultResponse<GeneratePasswordDto>.Ok(dataDto);
        }

        public async Task<ResultResponse<HealthCheckDto>> GetHealthCheck()
        {
            var url = $"{_settings.BaseUrl}/alive";

            var parameters = new Dictionary<string, object>
                {
                    { "x-api-key", _settings.ApiKey }
                };

            var dataDto = await _clientRestApi.GetAsync<HealthCheckDto>(
                 url,
                 parameters,
                 urlSegmentType: false,
                 useKey: true
             );

            return ResultResponse<HealthCheckDto>.Ok(dataDto);
        }

        public async Task<ResultResponse<PoliciesDto>> GetPolicies()
        {
            var url = $"{_settings.BaseUrl}/api/v1/policies";

            var parameters = new Dictionary<string, object>
                {
                    { "x-api-key", _settings.ApiKey }
                };
            var apiResponse = await _clientRestApi.GetAsync<SecmanApiResponse<PoliciesDto>>(
                url,
                parameters,
                urlSegmentType: false,
                useKey: true
            );

            return ResultResponse<PoliciesDto>.Ok(apiResponse.data!);

        }

        public async Task<ResultResponse<List<SecmanUserDto>>> GetSecmanUsers(string apikey)
        {

            var url = $"{_settings.BaseUrl}/api/v1/application/users";

            //var parameters = new Dictionary<string, object>
            //{
            //    { "x-api-key", _settings.ApiKey}
            //};

            var parameters = new Dictionary<string, object>
            {
                { "x-api-key", apikey}
            };
            var apiResponse = await _clientRestApi
            .GetAsync<SecmanApiResponse<List<SecmanUserDto>>>(
                url,
                parameters,
                urlSegmentType: false,
                useKey: true
        );

            return ResultResponse<List<SecmanUserDto>>.Ok(apiResponse.data!);
        }

        public async Task<ResultResponse<SecmanRolesData>> GetSecmanRoles()
        {
            var url = $"{_settings.BaseUrl}/api/v1/application_get_rols";

            var parameters = new Dictionary<string, object>
                {
                    { "x-api-key", _settings.ApiKey }
                };

            var apiResponse = await _clientRestApi
                .GetAsync<SecmanApiResponse<SecmanRolesData>>(
                    url,
                    parameters,
                    urlSegmentType: false,
                    useKey: true
                );

            return ResultResponse<SecmanRolesData>.Ok(apiResponse.data!);
        }

        public async Task<ResultResponse<RecoveryTokenDto>> RecoveryToken(GenerateRecoveryTokenCommand command)
        {
            var url = $"{_settings.BaseUrl}/api/v1/auth/password_reset/generate_recovery_token";

            var parameters = new Dictionary<string, object>
                {
                    {"x-api-key", _settings.ApiKey}
                };


            var apiResponse = await _clientRestApi.PostAsyncGeneric<RecoveryTokenDto>(
                url,
                body: command!,
                parameters: parameters,
                urlSegmentType: false
            );

            return ResultResponse<RecoveryTokenDto>.Ok(apiResponse);

        }

        //public async Task<ResultResponse<SecmanCreateUserResponseDto>> CreateUser(CreateUserSecmanCommand user)
        //{
        //    var url = $"{_settings.BaseUrl}/api/v1/application/users/new";

        //    //var parameters = new Dictionary<string, object>
        //    //{
        //    //    { "x-api-key", _settings.ApiKey }
        //    //};

        //    var parameters = new Dictionary<string, object>
        //    {
        //        { "x-api-key", user.SystemXApiKey }
        //    };

        //    // Usando el wrapper genérico SecmanApiResponse<T>
        //    var apiResponse = await _clientRestApi.PostAsync<SecmanApiResponse<SecmanCreateUserResponseDto>>(
        //        url,
        //        body: user,
        //        parameters: parameters,
        //        urlSegmentType: false
        //    );

        //    return ResultResponse<SecmanCreateUserResponseDto>.Ok(apiResponse.data!);
        //}

        public async Task<ResultResponse<SecmanCreateUserResponseDto>> CreateUser(CreateUserSecmanCommand user)
        {
            var url = $"{_settings.BaseUrl}/api/v1/application/users/new";

            var parameters = new Dictionary<string, object>
                {
                    { "x-api-key", user.SystemXApiKey }
                };

            try
            {
                var apiResponse = await _clientRestApi.PostAsync<SecmanApiResponse<SecmanCreateUserResponseDto>>(
                    url,
                    body: user,
                    parameters: parameters,
                    urlSegmentType: false
                );

                return ResultResponse<SecmanCreateUserResponseDto>.Ok(apiResponse.data!);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear usuario en Secman");
                return ResultResponse<SecmanCreateUserResponseDto>.Failure(
                    new Error(ErrorCodeResponse.Exception, $"Error inesperado: {ex.Message}")
                );
            }
        }



        public async Task<ResultResponse<DeleteUserResponseDto>> DeleteUserAsync(DeleteUserCommand command)
        {
            var url = $"{_settings.BaseUrl}/api/v1/application/user/delete";

            var parameters = new Dictionary<string, object>
                {
                    { "x-api-key", _settings.ApiKey }
                };

            // Como esta API espera JSON en el body, usamos PUT o POST según corresponda
            var apiResponse = await _clientRestApi.PutAsyncGeneric<DeleteUserResponseDto>(
                url,
                body: command,
                parameters: parameters,
                urlSegmentType: false
            );

            return ResultResponse<DeleteUserResponseDto>.Ok(apiResponse);
        }

        public async Task<ResultResponse<LoginSecmanResponseDto>> LoginAsync(LoginCommand command)
        {
            var url = $"{_settings.BaseUrl}/api/v1/auth/login";

            var parameters = new Dictionary<string, object>
                {
                    { "x-api-key", _settings.ApiKey }
                };

            var apiResponse = await _clientRestApi.PostAsync<LoginSecmanResponseDto>(

                 url,
                body: command,
                parameters: parameters,
                urlSegmentType: false
                );
            return ResultResponse<LoginSecmanResponseDto>.Ok(apiResponse);
        }

        public async Task<ResultResponse<ResetPasswordResponseDto>> ResetPasswordAsync(ResetPasswordCommand command)
        {
            try
            {
                var url = $"{_settings.BaseUrl}/api/v1/auth/password_reset/reset_password";

                var parameters = new Dictionary<string, object>
                {
                    { "x-api-key", _settings.ApiKey }
                };

                var apiResponse = await _clientRestApi.PostAsync<ResetPasswordResponseDto>(
                    url,
                    body: command,
                    parameters: parameters,
                    urlSegmentType: false
                );

                return ResultResponse<ResetPasswordResponseDto>.Ok(apiResponse);
            }
            catch (Exception ex)
            {
                var error = new Error(
                 ErrorCodeResponse.Exception, // o el que corresponda según tu enum
                 description: $"Error al resetear la contraseña: {ex.Message}"
              );

                return ResultResponse<ResetPasswordResponseDto>.Failure(error);


            }
        }
    

        public async Task<ResultResponse<ValidateTokenResponseDto>> ValidateTokenAsync(ValidateTokenCommand command)
        {
            var url = $"{_settings.BaseUrl}/api/v1/auth/validate_token";

            var parameters = new Dictionary<string, object>
            {
                { "x-api-key", _settings.ApiKey },
                { "bearerToken", command.Token }
            };

            var apiResponse = await _clientRestApi.PostAsync<ValidateTokenResponseDto>(
                    url,
                    body: null!,
                    parameters: parameters,
                    urlSegmentType: false
                );

            return ResultResponse<ValidateTokenResponseDto>.Ok(apiResponse);
        }

        public async Task<ResultResponse<LogoutResponseDto>>LogoutAsync(LogoutCommand command)
            {
                var url = $"{_settings.BaseUrl}/api/v1/auth/logout";

                var parameters = new Dictionary<string, object>
                {
                    { "x-api-key", _settings.ApiKey },
                    { "bearerToken", command.token }
                };

                var apiResponse = await _clientRestApi.PostAsync<LogoutResponseDto>(

                        url,
                        body: null!,
                        parameters: parameters,
                        urlSegmentType: false
                        );

                // Si hay un código distinto a 200(error), devolverlo tal cual
                if (apiResponse != null && apiResponse.code.HasValue && apiResponse.code != 200)
                    {
                        return ResultResponse<LogoutResponseDto>.Ok(apiResponse);
                    }

                // Si es 200 o la API devuelve {}, entonces devolvemos un DTO  consistente para que no retorne vacio
                var successResponse = new LogoutResponseDto
                {
                    code = 200,
                    message = "Logout successful"
                };

                return ResultResponse<LogoutResponseDto>.Ok(successResponse);

        }

    

    }



}




