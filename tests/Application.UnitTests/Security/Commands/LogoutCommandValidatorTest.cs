using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Commands.Logout;
using PNetAuthCoreService.Application.Security.Dto;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation.TestHelper;

namespace PNetAuthCoreService.Tests.Application.Security.Commands
{
    [TestFixture]
    public class LogoutCommandTests
    {
        private Mock<ISecmanApiClient> _secmanApiClientMock;
        private logoutCommandHandler _handler;

        [SetUp]
        public void Setup()
        {
            _secmanApiClientMock = new Mock<ISecmanApiClient>();
            _handler = new logoutCommandHandler(_secmanApiClientMock.Object);
        }

        // ----------------------------
        //  Validator Tests
        // ----------------------------
        [Test]
        public void Validator_Should_Fail_When_Token_Is_Empty()
        {
            var validator = new LogoutCommandValidator();
            var command = new LogoutCommand { Token = "" };

            var result = validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Token)
                .WithErrorMessage("El token es obligatorio para cerrar sesión.");
        }

        [Test]
        public void Validator_Should_Pass_When_Token_Is_Provided()
        {
            var validator = new LogoutCommandValidator();
            var command = new LogoutCommand { Token = "fake-token" };

            var result = validator.TestValidate(command);

            result.ShouldNotHaveValidationErrorFor(c => c.Token);
        }

        // ----------------------------
        // Handler Tests
        // ----------------------------
        [Test]
        public async Task Handle_Should_Call_LogoutAsync_And_Return_Result()
        {
            // Arrange
            var command = new LogoutCommand { Token = "fake-token" };

            var expectedResponse = ResultResponse<LogoutResponseDto>.Ok(new LogoutResponseDto
            {
                Message = "Logout exitoso"
            });

            _secmanApiClientMock
                .Setup(c => c.LogoutAsync(It.IsAny<LogoutCommand>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.Success); // propiedad correcta
            Assert.AreEqual("Logout exitoso", result.Data.Message);

            _secmanApiClientMock.Verify(c => c.LogoutAsync(command), Times.Once);
        }

    }
}
