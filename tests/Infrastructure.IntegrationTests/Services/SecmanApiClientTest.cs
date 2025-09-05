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
                Service_name = "Secman",
                status = true,
                Date = DateTime.UtcNow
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
            Assert.AreEqual("Secman", result.Data.Service_name);
            Assert.IsTrue(result.Data.status);
        }


        [Test]
        public async Task GetPolicies_ShouldReturnPoliciesDto()
        {
            var expectedPolicies = new PoliciesDto
            {
                CountSpecialCharacter = 1,
                SpecialCharacter = 1,
                MinimalLengthPassword = 8,
                CantMinimalLetter = 2,
                CantMinimalCapitalLetter = 1,
                CantMinimalNumber = 1,
                Created = DateTime.UtcNow.AddDays(-1),
                Updated = DateTime.UtcNow
            };

            var fakeResponse = new SecmanApiResponse<PoliciesDto> { Data = expectedPolicies };

            _mockClientRestApi
                .Setup(m => m.GetAsync<SecmanApiResponse<PoliciesDto>>(
                    $"{_settings.BaseUrl}/api/v1/policies",
                    It.Is<Dictionary<string, object>>(p => p["x-api-key"].ToString() == _settings.ApiKey),
                    false,
                    true))
                .ReturnsAsync(fakeResponse);

            var result = await _secmanApiClient.GetPolicies();

            Assert.IsTrue(result.Success);
            Assert.AreEqual(expectedPolicies.MinimalLengthPassword, result.Data.MinimalLengthPassword);
        }


        [Test]
        public async Task GetSecmanUsers_ShouldReturnListOfUsers()
        {
            var expectedUsers = new List<SecmanUserDto>
    {
        new SecmanUserDto { Id = 1, Email = "user1@test.com", FullName = "User One", Status = "Active" },
        new SecmanUserDto { Id = 2, Email = "user2@test.com", FullName = "User Two", Status = "Inactive" }
    };

            var fakeResponse = new SecmanApiResponse<List<SecmanUserDto>> { Data = expectedUsers };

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
            Assert.AreEqual("user1@test.com", result.Data[0].Email);
        }


        [Test]
        public async Task CreateUser_ShouldReturnCreatedUser()
        {
            // Arrange
            var command = new CreateUserCommand
            {
                Email = "user@test.com",
                fullname = "Test User",
                password = "Pass123!",
                status_id = 1,
                organization_id = 10,
                comment = "Test comment",
                SendPasswordByEmail = 1,
                is_internal = true,
                Roles = new List<SecmanRol> { new SecmanRol { Id = 1, Name = "Admin" } }
            };

            var expectedResponse = new SecmanCreateUserResponseDto
            {
                Id = 123,
                Email = command.Email,
                FullName = command.fullname,
                StatusId = command.status_id,
                Comment = command.comment,
                Created = DateTime.UtcNow.AddMinutes(-10),
                Updated = DateTime.UtcNow,
                NumberOfRetries = 0,
                LastLogin = null
            };

            var apiResponse = new SecmanApiResponse<SecmanCreateUserResponseDto>
            {
                Code = 200,
                Message = "User created",
                Data = expectedResponse
            };

            var expectedUrl = $"{_settings.BaseUrl}/api/v1/application/users/new";
            var expectedHeaders = new Dictionary<string, object> { { "x-api-key", _settings.ApiKey } };

            _mockClientRestApi
                .Setup(m => m.PostAsync<SecmanApiResponse<SecmanCreateUserResponseDto>>(
                    expectedUrl,
                    It.IsAny<CreateUserCommand>(),
                    expectedHeaders,
                    false, // urlSegmentType
                    false  // useKey
                ))
                .ReturnsAsync(apiResponse);

            // Act
            var result = await _secmanApiClient.CreateUser(command);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(expectedResponse.Id, result.Data.Id);
            Assert.AreEqual(expectedResponse.Email, result.Data.Email);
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

        [Test]
        public async Task LoginAsync_ShouldReturnLoginResponse()
        {
            // Arrange
            var command = new LoginCommand
            {
                app_name = "TestApp",
                Email = "user@test.com",
                Password = "SecurePass123"
            };

            var expectedResponse = new LoginResponseDto
            {
                Id = 1,
                Email = command.Email,
                FullName = "Test User",
                IsInternal = 1,
                FileNumber = "12345",
                Roles = new List<string> { "Admin", "User" },
                Token = "jwt-token-abc"
            };

            var url = $"{_settings.BaseUrl}/api/v1/auth/login";
            var headers = new Dictionary<string, object> { { "x-api-key", _settings.ApiKey } };

            _mockClientRestApi
                .Setup(m => m.PostAsync<LoginResponseDto>(
                    url,
                    command,
                    headers,
                    false, // urlSegmentType
                    false  // useKey
                ))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _secmanApiClient.LoginAsync(command);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(expectedResponse.Email, result.Data.Email);
            Assert.AreEqual(expectedResponse.Token, result.Data.Token);
            Assert.AreEqual(expectedResponse.Roles.Count, result.Data.Roles.Count);
        }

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
            var command = new LogoutCommand { Token = "expired-token-xyz" };

            var apiResponse = new LogoutResponseDto
            {
                Code = 401,
                Message = "Unauthorized"
            };

            var url = $"{_settings.BaseUrl}/api/v1/auth/logout";
            var headers = new Dictionary<string, object>
                {
                    { "x-api-key", _settings.ApiKey },
                    { "bearerToken", command.Token }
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
            Assert.AreEqual(401, result.Data.Code);
            Assert.AreEqual("Unauthorized", result.Data.Message);
        }

        [Test]
        public async Task LogoutAsync_ShouldReturnDefaultSuccessResponse_WhenCodeIs200OrNull()
        {
            // Arrange
            var command = new LogoutCommand { Token = "valid-token-abc" };

            var apiResponse = new LogoutResponseDto(); // Simula respuesta vacía o sin código

            var url = $"{_settings.BaseUrl}/api/v1/auth/logout";
            var headers = new Dictionary<string, object>
            {
                { "x-api-key", _settings.ApiKey },
                { "bearerToken", command.Token }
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
            Assert.AreEqual(200, result.Data.Code);
            Assert.AreEqual("Logout successful", result.Data.Message);
        }



    }
}
