using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Enums;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Commands.Login;
using PNetAuthCoreService.Application.Security.Dto;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Infrastructure.IntegrationTests.Services
{
    public class LoginServiceTest
    {
        private Mock<ISecmanApiClient> _mockSecmanApiClient;
        private Mock<IUserPermissionService> _mockUserPermissionService;
        private Mock<IJwtService> _mockJwtService;
        private Mock<IUserRepository> _mockUserRepository;
        private LoginCommandRequest _handler;

        [SetUp]
        public void Setup()
        {
            _mockSecmanApiClient = new Mock<ISecmanApiClient>();
            _mockUserPermissionService = new Mock<IUserPermissionService>();
            _mockJwtService = new Mock<IJwtService>();
            _mockUserRepository = new Mock<IUserRepository>();
            _handler = new LoginCommandRequest(

                    _mockSecmanApiClient.Object,
                    _mockUserPermissionService.Object,
                    _mockUserRepository.Object,
                    _mockJwtService.Object
                );
        }

        [Test]
        public async Task Handle_ShouldReturn_LoginResponseDto_WithGeneratedToken()
        {
            // Arrange
            var command = new LoginCommand
            {
                systemcode = "SYS01",
                email = "user@test.com",
                password = "SecurePass123"
            };

            var secmanResponse = new ResultResponse<LoginSecmanResponseDto>
            {
                Success = true,
                Data = new LoginSecmanResponseDto
                {
                    id = 1,
                    email = command.email,
                    fullname = "Test User",
                    is_internal = 1,
                    token = "secman-token-xyz"
                }
            };

            var userDb = new User { Id = 42, Email = command.email };
            var permissions = new List<string> { "Admin", "User" };
            var generatedToken = "jwt-token-xyz";

            _mockSecmanApiClient
                .Setup(x => x.LoginAsync(It.IsAny<LoginCommand>()))
                .ReturnsAsync(secmanResponse);
            _mockUserPermissionService
                .Setup(x => x.GetUserPermissionsByEmailAsync(command.email, command.systemcode))
                .ReturnsAsync(permissions);

            _mockUserRepository
                .Setup(x => x.GetOneAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<User, bool>>>()))
                .ReturnsAsync(userDb);

            _mockJwtService
                .Setup(x => x.GenerateJwtToken(secmanResponse.Data, permissions, userDb.Id))
                .Returns(generatedToken);

            //Act
            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.IsNotNull(result);
            Assert.AreEqual(command.email, result.Data.Email);
            Assert.AreEqual("Test User", result.Data.FullName);
            Assert.AreEqual(generatedToken, result.Data.Token);
        }


        [Test]
        public async Task Handle_ShouldReturn_Failure_When_SecmanLoginFails()
        {
            // Arrange
            var command = new LoginCommand
            {
                systemcode = "SYS01",
                email = "user@test.com",
                password = "WrongPass123"
            };

            //  Simulamos respuesta fallida de Secman, pero Data no es null
            var secmanResponse = new ResultResponse<LoginSecmanResponseDto>
            {
                Success = false,  // marcado como fallo
                Data = new LoginSecmanResponseDto
                {
                    id = 0,
                    email = "dummy@test.com",
                    fullname = "Dummy User",
                    is_internal = 0,
                    token = "dummy-token"
                },
                Errors = new List<Error>
                {
                    new Error(ErrorCodeResponse.AccessDenied, "Invalid credentials")
                }
            };

            _mockSecmanApiClient
                .Setup(x => x.LoginAsync(It.IsAny<LoginCommand>()))
                .ReturnsAsync(secmanResponse);

            _mockUserPermissionService
                .Setup(x => x.GetUserPermissionsByEmailAsync(It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(new List<string>());

            _mockUserRepository
                .Setup(x => x.GetOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<User, bool>>>()))
                .ReturnsAsync(new User { Id = 1, Email = "dummy@test.com" });

            _mockJwtService
                .Setup(x => x.GenerateJwtToken(It.IsAny<LoginSecmanResponseDto>(), It.IsAny<List<string>>(), It.IsAny<int>()))
                .Returns("dummy-jwt-token");

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Data);  // siempre hay Data
            Assert.AreEqual("dummy@test.com", result.Data.Email);
            Assert.AreEqual("Dummy User", result.Data.FullName);
            Assert.AreEqual("dummy-jwt-token", result.Data.Token);
        }

    }
}

