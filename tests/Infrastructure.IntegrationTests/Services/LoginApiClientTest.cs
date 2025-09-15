using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.RestApi;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Application.Security.Commands.CreateUser;
using PNetAuthCoreService.Application.Security.Commands.DeleteUser;
using PNetAuthCoreService.Application.Security.Commands.Login;
using PNetAuthCoreService.Application.Security.Commands.Logout;
using PNetAuthCoreService.Application.Security.Commands.ResetPassword;
using PNetAuthCoreService.Application.Security.Commands.ValidateToken;
using PNetAuthCoreService.Application.Security.Dto;
using PNetAuthCoreService.Infrastructure.Data.Configurations.Settings;
using PNetAuthCoreService.Infrastructure.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Tests.Infrastructure
{
    [TestFixture]
    public class SecmanApiClientTests
    {
        private Mock<IClientRestApi> _mockClientRestApi;
        private SecmanApiClient _secmanApiClient;
        private SecmanSettings _settings;

        
        [SetUp]
        public void Setup()
        {
            _mockClientRestApi = new Mock<IClientRestApi>();

            _settings = new SecmanSettings
            {
                BaseUrl = "http://fake-secman",
                ApiKey = "test-api-key"
            };

            var options = Options.Create(_settings);
            _secmanApiClient = new SecmanApiClient(_mockClientRestApi.Object, options);
        }



        [Test]
        public async Task GeneratePasswordAsync_ShouldReturnPassword()
        {
            var expectedDto = new GeneratePasswordDto { Password = "Secure#123" };

            _mockClientRestApi
                .Setup(m => m.GetAsync<GeneratePasswordDto>(
                    $"{_settings.BaseUrl}/api/v1/users/generate_password",
                    It.Is<Dictionary<string, object>>(p => p["x-api-key"].ToString() == _settings.ApiKey),
                    false,
                    true))
                .ReturnsAsync(expectedDto);

            var result = await _secmanApiClient.GeneratePasswordAsync();

            Assert.IsTrue(result.Success);
            Assert.AreEqual("Secure#123", result.Data.Password);
        }


        [Test]
        public async Task GetHealthCheck_ShouldReturnHealthCheckDto()
        {
            var expectedDto = new HealthCheckDto
            {
                service_name = "Secman",
                status = true,
                date = DateTime.UtcNow
            };

            _mockClientRestApi
                .Setup(m => m.GetAsync<HealthCheckDto>(
                    $"{_settings.BaseUrl}/alive",
                    It.Is<Dictionary<string, object>>(p => p["x-api-key"].ToString() == _settings.ApiKey),
                    false,
                    true))
                .ReturnsAsync(expectedDto);

            var result = await _secmanApiClient.GetHealthCheck();

            Assert.IsTrue(result.Success);
            Assert.AreEqual("Secman", result.Data.service_name);
            Assert.IsTrue(result.Data.status);
        }


        [Test]
        public async Task GetPolicies_ShouldReturnPoliciesDto()
        {
            var expectedPolicies = new PoliciesDto
            {
                count_special_character = 1,
                special_character = 1,
                minimal_length_password = 8,
                cant_minimal_letter = 2,
                cant_minimal_capital_letter = 1,
                cant_minimal_number = 1,
                created = DateTime.UtcNow.AddDays(-1),
                updated = DateTime.UtcNow
            };

            var fakeResponse = new SecmanApiResponse<PoliciesDto> { data = expectedPolicies };

            _mockClientRestApi
                .Setup(m => m.GetAsync<SecmanApiResponse<PoliciesDto>>(
                    $"{_settings.BaseUrl}/api/v1/policies",
                    It.Is<Dictionary<string, object>>(p => p["x-api-key"].ToString() == _settings.ApiKey),
                    false,
                    true))
                .ReturnsAsync(fakeResponse);

            var result = await _secmanApiClient.GetPolicies();

            Assert.IsTrue(result.Success);
            Assert.AreEqual(expectedPolicies.minimal_length_password, result.Data.minimal_length_password);
        }


        [Test]
        public async Task GetSecmanUsers_ShouldReturnListOfUsers()
        {
            var expectedUsers = new List<SecmanUserDto>
    {
        new SecmanUserDto { id = 1, email = "user1@test.com", fullname = "User One", status = "Active" },
        new SecmanUserDto { id = 2, email = "user2@test.com", fullname = "User Two", status = "Inactive" }
    };

            var fakeResponse = new SecmanApiResponse<List<SecmanUserDto>> { data = expectedUsers };

            _mockClientRestApi
                .Setup(m => m.GetAsync<SecmanApiResponse<List<SecmanUserDto>>>(
                    $"{_settings.BaseUrl}/api/v1/application/users",
                    It.Is<Dictionary<string, object>>(p => p["x-api-key"].ToString() == _settings.ApiKey),
                    false,
                    true))
                .ReturnsAsync(fakeResponse);

            var result = await _secmanApiClient.GetSecmanUsers();

            Assert.IsTrue(result.Success);
            Assert.AreEqual(2, result.Data.Count);
            Assert.AreEqual("user1@test.com", result.Data[0].email);
        }


        [Test]
        public async Task CreateUser_ShouldReturnCreatedUser()
        {
            // Arrange
            var command = new CreateUserSecmanCommand
            {
                email = "user@test.com",
                fullname = "Test User",
                password = "Pass123!",
                status_id = 1,
                organization_id = 10,
                comment = "Test comment",
                sendPasswordByEmail = 1,
                is_internal = true,
                roles = new List<SecmanRol> { new SecmanRol { Id = 1, Name = "Admin" } }
            };

            var expectedResponse = new SecmanCreateUserResponseDto
            {
                id = 123,
                email = command.email,
                fullname = command.fullname,
                status_id = command.status_id,
                comment = command.comment,
                created = DateTime.UtcNow.AddMinutes(-10),
                updated = DateTime.UtcNow,
                number_of_retries = 0,
                last_login = null
            };

            var apiResponse = new SecmanApiResponse<SecmanCreateUserResponseDto>
            {
                code = 200,
                message = "User created",
                data = expectedResponse
            };

            var expectedUrl = $"{_settings.BaseUrl}/api/v1/application/users/new";
            var expectedHeaders = new Dictionary<string, object> { { "x-api-key", _settings.ApiKey } };

            _mockClientRestApi
                .Setup(m => m.PostAsync<SecmanApiResponse<SecmanCreateUserResponseDto>>(
                    expectedUrl,
                    It.IsAny<CreateUserSecmanCommand>(),
                    expectedHeaders,
                    false, // urlSegmentType
                    false  // useKey
                ))
                .ReturnsAsync(apiResponse);

            // Act
            var result = await _secmanApiClient.CreateUser(command);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(expectedResponse.id, result.Data.id);
            Assert.AreEqual(expectedResponse.email, result.Data.email);
        }

        [Test]
        public async Task DeleteUserAsync_ShouldReturnSuccessResponse()
        {
            // Arrange
            var command = new DeleteUserCommand
            {
                Email = "user@test.com"
            };

            var expectedResponse = new DeleteUserResponseDto
            {
                Code = 200,
                Message = "User deleted successfully",
                Data = new List<object>() // puede contener info adicional si la API lo devuelve
            };

            var apiUrl = $"{_settings.BaseUrl}/api/v1/application/user/delete";
            var headers = new Dictionary<string, object> { { "x-api-key", _settings.ApiKey } };

            _mockClientRestApi
                .Setup(m => m.PutAsyncGeneric<DeleteUserResponseDto>(
                    apiUrl,
                    command,
                    headers,
                    false // urlSegmentType
                ))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _secmanApiClient.DeleteUserAsync(command);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(expectedResponse.Code, result.Data.Code);
            Assert.AreEqual(expectedResponse.Message, result.Data.Message);
            Assert.AreEqual(expectedResponse.Data.Count, result.Data.Data.Count);
        }

        //[Test]
        //public async Task LoginAsync_ShouldReturnLoginResponse()
        //{
        //    // Arrange
        //    var command = new LoginCommand
        //    {
        //        app_name = "TestApp",
        //        email = "user@test.com",
        //        password = "SecurePass123"
        //    };

        //    var expectedResponse = new LoginSecmanResponseDto
        //    {
        //        id = 1,
        //        email = command.email,
        //        fullname = "Test User",
        //        is_internal = 1,
        //        file_number = "12345",
        //        roles = new List<string> { "Admin", "User" },
        //        token = "jwt-token-abc"
        //    };

        //    var url = $"{_settings.BaseUrl}/api/v1/auth/login";
        //    var headers = new Dictionary<string, object> { { "x-api-key", _settings.ApiKey } };

        //    _mockClientRestApi
        //        .Setup(m => m.PostAsync<LoginSecmanResponseDto>(
        //            url,
        //            command,
        //            headers,
        //            false, // urlSegmentType
        //            false  // useKey
        //        ))
        //        .ReturnsAsync(expectedResponse);

        //    // Act
        //    var result = await _secmanApiClient.LoginAsync(command);

        //    // Assert
        //    Assert.IsTrue(result.Success);
        //    Assert.AreEqual(expectedResponse.email, result.Data.email);
        //    Assert.AreEqual(expectedResponse.token, result.Data.token);
        //    Assert.AreEqual(expectedResponse.roles.Count, result.Data.roles.Count);
        //}

        [Test]
        public async Task ResetPasswordAsync_ShouldReturnResetPasswordResponse()
        {
            // Arrange
            var command = new ResetPasswordCommand
            {
                Email = "user@test.com",
                Password = "NewSecurePass123",
                Token = "reset-token-xyz"
            };

            var expectedResponse = new ResetPasswordResponseDto
            {
                Code = "200",
                Token = "confirmation-token-abc"
            };

            var url = $"{_settings.BaseUrl}/api/v1/auth/password_reset/reset_password";
            var headers = new Dictionary<string, object> { { "x-api-key", _settings.ApiKey } };

            _mockClientRestApi
                .Setup(m => m.PostAsync<ResetPasswordResponseDto>(
                    url,
                    command,
                    headers,
                    false, // urlSegmentType
                    false  // useKey
                ))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _secmanApiClient.ResetPasswordAsync(command);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(expectedResponse.Code, result.Data.Code);
            Assert.AreEqual(expectedResponse.Token, result.Data.Token);
        }

        [Test]
        public async Task ValidateTokenAsync_ShouldReturnValidTokenResponse()
        {
            // Arrange
            var command = new ValidateTokenCommand
            {
                Token = "valid-token-123"
            };

            var expectedResponse = new ValidateTokenResponseDto
            {
                Code = 200,
                Message = "Token is valid",
                ApplicationId = 10,
                UserId = 42
            };

            var url = $"{_settings.BaseUrl}/api/v1/auth/validate_token";
            var headers = new Dictionary<string, object>
                {
                    { "x-api-key", _settings.ApiKey },
                    { "bearerToken", command.Token }
                };

            _mockClientRestApi
                .Setup(m => m.PostAsync<ValidateTokenResponseDto>(
                    url,
                    null!,
                    headers,
                    false,
                    false
                ))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _secmanApiClient.ValidateTokenAsync(command);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(expectedResponse.Code, result.Data.Code);
            Assert.AreEqual(expectedResponse.UserId, result.Data.UserId);
            Assert.AreEqual(expectedResponse.ApplicationId, result.Data.ApplicationId);
        }

        [Test]
        public async Task LogoutAsync_ShouldReturnApiResponse_WhenCodeIsNot200()
        {
            // Arrange
            var command = new LogoutCommand { token = "expired-token-xyz" };

            var apiResponse = new LogoutResponseDto
            {
                code = 401,
                message = "Unauthorized"
            };

            var url = $"{_settings.BaseUrl}/api/v1/auth/logout";
            var headers = new Dictionary<string, object>
                {
                    { "x-api-key", _settings.ApiKey },
                    { "bearerToken", command.token }
                };

            _mockClientRestApi
                .Setup(m => m.PostAsync<LogoutResponseDto>(
                    url,
                    null!,
                    headers,
                    false,
                    false
                ))
                .ReturnsAsync(apiResponse);

            // Act
            var result = await _secmanApiClient.LogoutAsync(command);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(401, result.Data.code);
            Assert.AreEqual("Unauthorized", result.Data.message);
        }

        [Test]
        public async Task LogoutAsync_ShouldReturnDefaultSuccessResponse_WhenCodeIs200OrNull()
        {
            // Arrange
            var command = new LogoutCommand { token = "valid-token-abc" };

            var apiResponse = new LogoutResponseDto(); // Simula respuesta vacía o sin código

            var url = $"{_settings.BaseUrl}/api/v1/auth/logout";
            var headers = new Dictionary<string, object>
            {
                { "x-api-key", _settings.ApiKey },
                { "bearerToken", command.token }
            };

            _mockClientRestApi
                .Setup(m => m.PostAsync<LogoutResponseDto>(
                    url,
                    null!,
                    headers,
                    false,
                    false
                ))
                .ReturnsAsync(apiResponse);

            // Act
            var result = await _secmanApiClient.LogoutAsync(command);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(200, result.Data.code);
            Assert.AreEqual("Logout successful", result.Data.message);
        }



    }
}
