using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Enums;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Common.Enums;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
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
    public class CreateInternalUserUnitTest
    {
        private Mock<IRegistrationService> _mockRegistrationService;
        private Mock<IRegistrationHelperService> _mockHelperService;
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private Mock<ILogger<CreateInternalUserCommandHandler>> _mockLogger;
        private Mock<ISecmanApiClient> _mockSecmanApiClient;
        private CreateInternalUserCommandHandler _handler;

        [SetUp]
        public void Setup()
        {
            _mockRegistrationService = new Mock<IRegistrationService>();
            _mockHelperService = new Mock<IRegistrationHelperService>();
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockLogger = new Mock<ILogger<CreateInternalUserCommandHandler>>();
            _mockSecmanApiClient = new Mock<ISecmanApiClient>();

            _handler = new CreateInternalUserCommandHandler(
                _mockUnitOfWork.Object,
                _mockSecmanApiClient.Object,
                _mockLogger.Object,
                Mock.Of<IUserPNetSystemProfileRepository>(),
                _mockRegistrationService.Object,
                _mockHelperService.Object
            );
        }

        [Test]
        public async Task Handle_WhenSecmanUserInvalidState_ShouldReturnFailure()
        {
            // Arrange
            var request = new InternalUserDto { Email = "test@example.com" };
            var command = new CreateInternalUserCommand(request);

            _mockHelperService.Setup(x => x.VerifySecmanUserAsync(It.IsAny<string>()))
                .ReturnsAsync(new PNetAuthCoreService.Application.Users.Dto.Response.SecmanUserVerificationResult
                {
                    Action = SecmanUserAction.InvalidState,
                    ErrorMessage = "Invalid state"
                });

            _mockUnitOfWork.Setup(x => x.BeginTransactionAsync())
                .Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            //result.Errors.Should().Contain(e => e.Code == "FieldDataInvalid");
            _mockUnitOfWork.Verify(x => x.RollbackAsync(), Times.Once);
        }

        [Test]
        public async Task Handle_WhenCreateInAuthCoreOnly_ShouldCommitTransaction()
        {
            // Arrange
            var request = new InternalUserDto { Email = "test@example.com" };
            var command = new CreateInternalUserCommand(request);
            var expectedResponse = new CreateUserResponseDto();

            _mockHelperService.Setup(x => x.VerifySecmanUserAsync(It.IsAny<string>()))
                .ReturnsAsync(new PNetAuthCoreService.Application.Users.Dto.Response.SecmanUserVerificationResult
                {
                    Action = SecmanUserAction.CreateInAuthCoreOnly
                });

            _mockUnitOfWork.Setup(x => x.BeginTransactionAsync())
                .Returns(Task.CompletedTask);

            _mockRegistrationService.Setup(x => x.CreateInternalInAuthCore(It.IsAny<CreateInternalUserCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(ResultResponse<CreateUserResponseDto>.Ok(expectedResponse));

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeTrue();
            _mockUnitOfWork.Verify(x => x.CommitAsync(), Times.Once);
        }

        [Test]
        public async Task Handle_WhenCreateInBothSystems_SecmanFails_ShouldRollback()
        {
            // Arrange
            var request = new InternalUserDto { Email = "test@example.com" };
            var command = new CreateInternalUserCommand(request);

            _mockHelperService.Setup(x => x.VerifySecmanUserAsync(It.IsAny<string>()))
                .ReturnsAsync(new PNetAuthCoreService.Application.Users.Dto.Response.SecmanUserVerificationResult
                {
                    Action = SecmanUserAction.CreateInBothSystems
                });

            _mockSecmanApiClient.Setup(x => x.CreateUser(It.IsAny<PNetAuthCoreService.Application.Security.Commands.CreateUser.CreateUserCommand>()))
               .ReturnsAsync(ResultResponse<SecmanCreateUserResponseDto>.Failure(new Error(ErrorCodeResponse.Exception, "Secman error")));
           

            _mockUnitOfWork.Setup(x => x.BeginTransactionAsync())
                .Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            _mockUnitOfWork.Verify(x => x.RollbackAsync(), Times.Once);
        }

        [Test]
        public async Task Handle_WhenExceptionThrown_ShouldRollbackAndLogError()
        {
            // Arrange
            var request = new InternalUserDto { Email = "test@example.com" };
            var command = new CreateInternalUserCommand(request);

            _mockHelperService.Setup(x => x.VerifySecmanUserAsync(It.IsAny<string>()))
                .ThrowsAsync(new Exception("Test exception"));

            _mockUnitOfWork.Setup(x => x.BeginTransactionAsync())
                .Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            _mockUnitOfWork.Verify(x => x.RollbackAsync(), Times.Once);
            _mockLogger.Verify(x => x.LogError(It.IsAny<Exception>(), It.IsAny<string>(), It.IsAny<object[]>()), Times.Once);
        }
    }
}
