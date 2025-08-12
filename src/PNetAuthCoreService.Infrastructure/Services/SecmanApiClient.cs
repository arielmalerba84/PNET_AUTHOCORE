using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.RestApi;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Security.Commands;
using PNetAuthCoreService.Application.Security.Dto;
using PNetAuthCoreService.Infrastructure.Data.Configurations;
using RestSharp;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Infrastructure.Services
{
    public class SecmanApiClient : ISecmanApiClient
    {
        private readonly IClientRestApi _clientRestApi;
        private readonly SecmanSettings _settings;

        public SecmanApiClient(IClientRestApi clientRestApi, IOptions<SecmanSettings> options)
        {
            _clientRestApi = clientRestApi;
            _settings = options.Value;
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

            return ResultResponse<PoliciesDto>.Ok(apiResponse.Data!);

        }

        public async Task<ResultResponse<List<SecmanUserDto>>> GetSecmanUsers()
        {

            var url = $"{_settings.BaseUrl}/api/v1/application/users";

            var parameters = new Dictionary<string, object>
            {
                { "x-api-key", _settings.ApiKey}
            };

            var apiResponse = await _clientRestApi
            .GetAsync<SecmanApiResponse<List<SecmanUserDto>>>(
                url,
                parameters,
                urlSegmentType: false,
                useKey: true
        );

            return ResultResponse<List<SecmanUserDto>>.Ok(apiResponse.Data!);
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
            
            return ResultResponse<SecmanRolesData>.Ok(apiResponse.Data!);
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

        public async Task<ResultResponse<SecmanCreateUserResponseDto>> CreateUser(CreateUserCommand user)
        {
            var url = $"{_settings.BaseUrl}/api/v1/application/users/new";

            var parameters = new Dictionary<string, object>
    {
        { "x-api-key", _settings.ApiKey }
    };

            var apiResponse = await _clientRestApi.PostAsync<Application.Security.Dt.SecmanApiResponse>(
          url,
          body: user,
          parameters: parameters,
          urlSegmentType: false
      );

            // Mapear el contenido 'data' dentro del ResultResponse
            return ResultResponse<SecmanCreateUserResponseDto>.Ok(apiResponse.Data);
        }
    }


}

