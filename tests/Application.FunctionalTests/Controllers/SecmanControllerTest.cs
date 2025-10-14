using NUnit.Framework;
using Moq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PNetAuthCoreService.Api.Controllers;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Security.Commands.Login;
using PNetAuthCoreService.Application.Security.Commands.Logout;
using PNetAuthCoreService.Application.Security.Commands.ValidateToken;
using PNetAuthCoreService.Application.Security.Commands.ResetPassword;
using PNetAuthCoreService.Application.Security.Commands.GenerateRecoveryToken;
using PNetAuthCoreService.Application.Security.Commands.CreateUser;
using PNetAuthCoreService.Application.Security.Commands.DeleteUser;
using PNetAuthCoreService.Application.Security.Queries.GeneratePassword;
using PNetAuthCoreService.Application.Security.Queries.HealthCheck;
using PNetAuthCoreService.Application.Security.Queries.Policies;
using PNetAuthCoreService.Application.Security.Queries.SecmanUsers;
using PNetAuthCoreService.Application.Security.Queries.SecmanRoles;
using PNetAuthCoreService.Application.Security.Dto;
using PNetAuthCoreService.Application.Role.Dto;
using MediatR;
using System.Collections.Generic;
using System;

namespace PNetAuthCoreService.Tests.Controllers
{
    [TestFixture]
    public class SecmanControllerTests
    {
        private Mock<ISender> _mockSender = null!;
        private LoginController _controller = null!;

        [SetUp]
        public void Setup()
        {
            _mockSender = new Mock<ISender>();
            _controller = new LoginController();
        }

        #region Login

        [Test]
        public async Task Login_ShouldReturn_LoginResponseDto()
        {
            //Arrange
            var command = new LoginCommand
            {
                systemcode = "SYS01",
                email ="user@test.com",
                password = "SecurePass123"
            };

            var expectedResponse = new LoginResponseDto
            {
                Email = command.email,
                FullName ="Test User",
                Token = "jwt-token-abc"
            };
            var resultResponse = new ResultResponse<LoginResponseDto>
            {
                Success = true,
                Data = expectedResponse,
                Errors = []
            };

            _mockSender
                .Setup(s => s.Send(It.IsAny<LoginCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(resultResponse);
            
            //Act
            var result = await _controller.Login(_mockSender.Object,command);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Success);
            Assert.AreEqual(expectedResponse.Email, result.Data.Email);
            Assert.AreEqual(expectedResponse.FullName, result.Data.FullName);
            Assert.AreEqual(expectedResponse.Token, result.Data.Token);

        }
        
            #endregion

            #region ValidateToken
            [Test]
        public async Task ValidateToken_ShouldReturnValidationResult()
        {
            var command = new ValidateTokenCommand { Token = "valid-token" };
            var expected = new ValidateTokenResponseDto { Code = 200, Message = "Valid", ApplicationId = 1, UserId = 99 };

            _mockSender.Setup(s => s.Send(command, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(ResultResponse<ValidateTokenResponseDto>.Ok(expected));

            var result = await _controller.ValidateToken(_mockSender.Object, command);

            Assert.IsTrue(result.Success);
            Assert.AreEqual(99, result.Data.UserId);
        }
        #endregion

        #region Logout
        [Test]
        public async Task Logout_ShouldReturnLogoutResponse()
        {
            var command = new LogoutCommand { token = "logout-token" };
            var expected = new LogoutResponseDto { code = 200, message = "Logout successful" };

            _mockSender.Setup(s => s.Send(command, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(ResultResponse<LogoutResponseDto>.Ok(expected));

            var result = await _controller.Logout(_mockSender.Object, command);

            Assert.IsTrue(result.Success);
            Assert.AreEqual("Logout successful", result.Data.message);
        }
        #endregion

        #region ResetPassword
        [Test]
        public async Task ResetPassword_ShouldReturnResetResponse()
        {
            var command = new ResetPasswordCommand { Email = "user@test.com", Password = "newpass", Token = "token123" };
            var expected = new ResetPasswordResponseDto { Code = "200", Token = "reset-token" };

            _mockSender.Setup(s => s.Send(command, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(ResultResponse<ResetPasswordResponseDto>.Ok(expected));

            var result = await _controller.ResetPassword(_mockSender.Object, command);

            Assert.IsTrue(result.Success);
            Assert.AreEqual("reset-token", result.Data.Token);
        }
        #endregion

        #region GenerateRecoveryToken
        [Test]
        public async Task GenerateRecoveryToken_ShouldReturnToken()
        {
            var command = new GenerateRecoveryTokenCommand { Email = "user@test.com" };
            var expected = new RecoveryTokenDto { Token = "recovery-token" };

            _mockSender.Setup(s => s.Send(command, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(ResultResponse<RecoveryTokenDto>.Ok(expected));

            var result = await _controller.GenerateRecoveryToken(_mockSender.Object, command);

            Assert.IsTrue(result.Success);
            Assert.AreEqual("recovery-token", result.Data.Token);
        }
        #endregion

        #region CreateUser
        //[Test]
        //public async Task CreateUser_ShouldReturnCreatedUser()
        //{
        //    var command = new CreateUserCommand { Email = "new@user.com", FullName = "New User" };
        //    var expected = new SecmanCreateUserResponseDto { Email = command.Email };

        //    _mockSender.Setup(s => s.Send(command, It.IsAny<CancellationToken>()))
        //               .ReturnsAsync(ResultResponse<SecmanCreateUserResponseDto>.Ok(expected));

        //    var result = await _controller.CreateUser(_mockSender.Object, command);

        //    Assert.IsTrue(result.Success);
        //    Assert.AreEqual("new@user.com", result.Data.Email);
        //}
        #endregion

        #region DeleteUser
        //[Test]
        //public async Task DeleteUser_ShouldReturnDeleteConfirmation()
        //{
        //    var command = new DeleteUserCommand { Email = "delete@user.com" };
        //    var expected = new DeleteUserResponseDto { Message = "User deleted" };

        //    _mockSender.Setup(s => s.Send(command, It.IsAny<CancellationToken>()))
        //               .ReturnsAsync(ResultResponse<DeleteUserResponseDto>.Ok(expected));

        //    var result = await _controller.DeleteUser(_mockSender.Object, command);

        //    Assert.IsTrue(result.Success);
        //    Assert.AreEqual("User deleted", result.Data.Message);
        //}
        #endregion

        #region GeneratePassword
        [Test]
        public async Task GeneratePassword_ShouldReturnSecurePassword()
        {
            var expected = new GeneratePasswordDto { Password = "Secure123!" };

            _mockSender.Setup(s => s.Send(It.IsAny<GeneratePasswordQuery>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(ResultResponse<GeneratePasswordDto>.Ok(expected));

            var result = await _controller.GeneratePassword(_mockSender.Object);

            Assert.IsTrue(result.Success);
            Assert.AreEqual("Secure123!", result.Data.Password);
        }
        #endregion

        #region HealthCheck
        [Test]
        public async Task GetHealthCheck_ShouldReturnStatus()
        {
            var expected = new HealthCheckDto
            {
                service_name = "SecmanService",
                status = true,
                date = DateTime.UtcNow
            };

            _mockSender.Setup(s => s.Send(It.IsAny<GetHealthCheckQuery>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(ResultResponse<HealthCheckDto>.Ok(expected));

            var result = await _controller.GetHealthCheck(_mockSender.Object);

            Assert.IsTrue(result.Success);
            Assert.IsTrue(result.Data.status);
            Assert.AreEqual("SecmanService", result.Data.service_name);
        }
        #endregion

        #region Policies
        [Test]
        public async Task GetPolicies_ShouldReturnSecurityPolicies()
        {
            var expected = new PoliciesDto
            {
                count_special_character = 2,
                minimal_length_password = 8,
                message = "Política actualizada"
            };

            _mockSender.Setup(s => s.Send(It.IsAny<GetPoliciesQuery>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(ResultResponse<PoliciesDto>.Ok(expected));

            var result = await _controller.GetPolicies(_mockSender.Object);

            Assert.IsTrue(result.Success);
            Assert.AreEqual(8, result.Data.minimal_length_password);
            Assert.AreEqual(2, result.Data.count_special_character);
            Assert.AreEqual("Política actualizada", result.Data.message);
        }
        #endregion

        #region GetUsers
        [Test]
        public async Task GetUsers_ShouldReturnUserList()
        {
            var expected = new List<SecmanUserDto> { new() { email = "user@test.com" } };

            _mockSender.Setup(s => s.Send(It.IsAny<GetSecmanUsersQuery>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(ResultResponse<List<SecmanUserDto>>.Ok(expected));

            var result = await _controller.GetUsers(_mockSender.Object);

            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.Data.Count);
            Assert.AreEqual("user@test.com", result.Data[0].email);
        }
        #endregion

        
        #region GetRoles
        [Test]
        public async Task GetRoles_ShouldReturnRoleList()
        {
            var expected = new SecmanRolesData
            {
                Description = "Roles disponibles",
                RedirectUrl = "/roles",
                Roles = new List<SecmanRol>
                {
                    new SecmanRol { Name = "Admin" },
                    new SecmanRol { Name = "User" }
                }
            };

            _mockSender.Setup(s => s.Send(It.IsAny<GetSecmanRolesQuery>(), It.IsAny<CancellationToken>()))
                       .ReturnsAsync(ResultResponse<SecmanRolesData>.Ok(expected));

            var result = await _controller.GetRoles(_mockSender.Object);

            Assert.IsTrue(result.Success);
            Assert.AreEqual("Roles disponibles", result.Data.Description);
            Assert.AreEqual(2, result.Data.Roles.Count);
            Assert.AreEqual("Admin", result.Data.Roles[0].Name);
            Assert.AreEqual("User", result.Data.Roles[1].Name);
        }
        #endregion
    }
}

