using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Enums;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Common.Enums;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Commands.CreateUser;
using PNetAuthCoreService.Application.Security.Dto;
using PNetAuthCoreService.Application.Users.Commands.CreateUser;
using PNetAuthCoreService.Application.Users.Dto.Request;
using PNetAuthCoreService.Application.Users.Dto.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Users.Commands
{
    [TestFixture]
    public class CreateExternalUserUnitTest
    {

        private Mock<IRegistrationService> _mockRegistrationService;
        private Mock<IRegistrationHelperService> _mockHelperService;
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private Mock<ISecmanApiClient> _mockSecmanApiClient;
        private Mock<ILogger<CreateExternalUserCommandHandler>> _mockLogger;
        private CreateExternalUserCommandHandler _handler;

        [SetUp]
        public void Setup()
        {
            _mockRegistrationService = new Mock<IRegistrationService>();
            _mockHelperService = new Mock<IRegistrationHelperService>();
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockSecmanApiClient = new Mock<ISecmanApiClient>();
            _mockLogger = new Mock<ILogger<CreateExternalUserCommandHandler>>();

            _handler = new CreateExternalUserCommandHandler(
                _mockUnitOfWork.Object,
                _mockSecmanApiClient.Object,
                _mockLogger.Object,
                _mockRegistrationService.Object,
                _mockHelperService.Object
            );
        }

        [Test]
        public async Task Handle_WhenSecmanUserHasInvalidState_ShouldReturnFailure()
        {
            // Arrange
            var email = "test@example.com";
            var command = new CreateExternalUserCommand(new ExternalUserDto { Email = email });

            var verificationResult = new SecmanUserVerificationResult
            {
                Action = SecmanUserAction.InvalidState,
                ErrorMessage = "Estado inválido"
            };

            _mockHelperService.Setup(x => x.VerifySecmanUserAsync(email))
                .ReturnsAsync(verificationResult);

            _mockUnitOfWork.Setup(x => x.BeginTransactionAsync())
                .Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
           // result.Errors.Should()(ErrorCodeResponse.FieldDataInvalid);
            _mockUnitOfWork.Verify(x => x.RollbackAsync(), Times.Once);
        }

        [Test]
        public async Task Handle_WhenSecmanUserIsActive_ShouldCreateUserInAuthCoreOnly()
        {
            // Arrange
            var email = "test@example.com";
            var command = new CreateExternalUserCommand(new ExternalUserDto { Email = email });

            var verificationResult = new SecmanUserVerificationResult
            {
                Action = SecmanUserAction.CreateInAuthCoreOnly
            };

            var expectedResponse = ResultResponse<CreateUserResponseDto>.Ok(new CreateUserResponseDto
            {
                UserId = 1,
                Message = "Alta exitosa",
                Success = true
            });

            _mockHelperService.Setup(x => x.VerifySecmanUserAsync(email))
                .ReturnsAsync(verificationResult);

            _mockUnitOfWork.Setup(x => x.BeginTransactionAsync())
                .Returns(Task.CompletedTask);

            _mockRegistrationService.Setup(x => x.CreateExternalInAuthCore(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeTrue();
            result.Data.UserId.Should().Be(1);
            _mockUnitOfWork.Verify(x => x.CommitAsync(), Times.Once);
            _mockUnitOfWork.Verify(x => x.RollbackAsync(), Times.Never);
        }

        [Test]
   
        public async Task Handle_WhenSecmanUserDoesNotExist_ShouldCreateUserInBothSystems()
        {
            // Arrange
            var email = "test@example.com";
            var command = new CreateExternalUserCommand(new ExternalUserDto { Email = email });

            var verificationResult = new SecmanUserVerificationResult
            {
                Action = SecmanUserAction.CreateInBothSystems
            };

            // Crear una respuesta exitosa de Secman con el tipo correcto
            var secmanResponse = ResultResponse<SecmanCreateUserResponseDto>.Ok(new SecmanCreateUserResponseDto());
            var authCoreResponse = ResultResponse<CreateUserResponseDto>.Ok(new CreateUserResponseDto
            {
                UserId = 1,
                Message = "Alta exitosa",
                Success = true
            });

            _mockHelperService.Setup(x => x.VerifySecmanUserAsync(email))
                .ReturnsAsync(verificationResult);

            _mockHelperService.Setup(x => x.CreateSecmanExtUserCommand(command, It.IsAny<CancellationToken>()))
                .Returns(new PNetAuthCoreService.Application.Security.Commands.CreateUser.CreateUserCommand());

            _mockSecmanApiClient.Setup(x => x.CreateUser(It.IsAny<PNetAuthCoreService.Application.Security.Commands.CreateUser.CreateUserCommand>()))
                .ReturnsAsync(secmanResponse);

            _mockRegistrationService.Setup(x => x.CreateExternalInAuthCore(command, It.IsAny<CancellationToken>()))
                .ReturnsAsync(authCoreResponse);

            _mockUnitOfWork.Setup(x => x.BeginTransactionAsync())
                .Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeTrue();
            result.Data.UserId.Should().Be(1);
            _mockUnitOfWork.Verify(x => x.CommitAsync(), Times.Once);
            _mockUnitOfWork.Verify(x => x.RollbackAsync(), Times.Never);
            _mockSecmanApiClient.Verify(x => x.CreateUser(It.IsAny<PNetAuthCoreService.Application.Security.Commands.CreateUser.CreateUserCommand>()), Times.Once);
        }
    }
}
