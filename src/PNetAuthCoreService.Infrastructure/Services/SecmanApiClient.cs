using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.RestApi;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Role.Dto;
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
            var apiResponse = await _clientRestApi.GetAsync<ApiResponse<PoliciesDto>>(
                url,
                parameters,
                urlSegmentType: false,
                useKey: true
            );

            return ResultResponse<PoliciesDto>.Ok(apiResponse.Data!);

        }
    }
}
