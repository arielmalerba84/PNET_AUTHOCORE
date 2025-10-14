using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Commands.ValidateToken;
using PNetAuthCoreService.Application.Security.Dto;
using PNetAuthCoreService.Application.Security.Queries.ValidateToken;
using System.Threading;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Tests.Application.Security.Commands
{
    [TestFixture]
    public class ValidateTokenCommandValidatorTest    {
        private Mock<ISecmanApiClient> _secmanApiClientMock;
        private ValidateTokenCommandHandler _handler;

        [SetUp]
        public void Setup()
        {
            _secmanApiClientMock = new Mock<ISecmanApiClient>();
            _handler = new ValidateTokenCommandHandler(_secmanApiClientMock.Object);
        }

        // -------------------------
        // Validator Tests
        // -------------------------
        [Test]
        public void Validator_Should_Fail_When_Token_Is_Empty()
        {
            var validator = new ValidateTokenCommandValidator();
            var command = new ValidateTokenCommand { Token = "" };

            var result = validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Token)
                .WithErrorMessage("El token es obligatorio para validar.");
        }

        [Test]
        public void Validator_Should_Pass_When_Token_Is_Valid()
        {
            var validator = new ValidateTokenCommandValidator();
            var command = new ValidateTokenCommand { Token = "valid-token" };

            var result = validator.TestValidate(command);

            result.ShouldNotHaveAnyValidationErrors();
        }

        // -------------------------
        // Handler Tests
        // -------------------------
        [Test]
        public async Task Handle_Should_Call_ValidateTokenAsync_And_Return_Success()
        {
            // Arrange
            var command = new ValidateTokenCommand { Token = "valid-token" };

            var expectedResponse = ResultResponse<ValidateTokenResponseDto>.Ok(
                new ValidateTokenResponseDto
                {
                    Code = 200,
                    Message = "Token válido",
                    ApplicationId = 10,
                    UserId = 5
                });

            _secmanApiClientMock
                .Setup(c => c.ValidateTokenAsync(It.IsAny<ValidateTokenCommand>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(200, result.Data.Code);
            Assert.AreEqual("Token válido", result.Data.Message);
            Assert.AreEqual(10, result.Data.ApplicationId);
            Assert.AreEqual(5, result.Data.UserId);

            _secmanApiClientMock.Verify(c => c.ValidateTokenAsync(command), Times.Once);
        }

        [Test]
        public async Task Handle_Should_Return_Failure_When_Api_Returns_Error()
        {
            // Arrange
            var command = new ValidateTokenCommand { Token = "invalid-token" };
            var expectedResponse = ResultResponse<ValidateTokenResponseDto>.Failure();

            _secmanApiClientMock
                .Setup(c => c.ValidateTokenAsync(It.IsAny<ValidateTokenCommand>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.IsNull(result.Data);

            _secmanApiClientMock.Verify(c => c.ValidateTokenAsync(command), Times.Once);
        }
    }
}
