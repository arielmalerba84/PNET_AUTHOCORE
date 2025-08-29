using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Wrappers;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Commands.ResetPassword;
using PNetAuthCoreService.Application.Security.Dto;
using System.Threading;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Tests.Application.Security.Commands
{
    [TestFixture]
    public class ResetPasswordCommandTests
    {
        private Mock<ISecmanApiClient> _secmanApiClientMock;
        private ResetPasswordCommandHandler _handler;

        [SetUp]
        public void Setup()
        {
            _secmanApiClientMock = new Mock<ISecmanApiClient>();
            _handler = new ResetPasswordCommandHandler(_secmanApiClientMock.Object);
        }

        // ----------------------------
        // Validator Tests
        // ----------------------------
        [Test]
        public void Validator_Should_Fail_When_Fields_Are_Empty()
        {
            var validator = new ResetPasswordCommandValidator();
            var command = new ResetPasswordCommand
            {
                Email = "",
                Password = "",
                Token = ""
            };

            var result = validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Email)
                .WithErrorMessage("El email es obligatorio.");
            result.ShouldHaveValidationErrorFor(c => c.Password)
                .WithErrorMessage("La nueva contraseña es obligatoria.");
            result.ShouldHaveValidationErrorFor(c => c.Token)
                .WithErrorMessage("El token es obligatorio.");
        }

        [Test]
        public void Validator_Should_Fail_When_Email_Is_Invalid()
        {
            var validator = new ResetPasswordCommandValidator();
            var command = new ResetPasswordCommand
            {
                Email = "invalid-email",
                Password = "Password123!!",
                Token = "token123"
            };

            var result = validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.Email)
                .WithErrorMessage("El email no tiene un formato válido.");
        }

        [Test]
        public void Validator_Should_Pass_When_All_Fields_Are_Valid()
        {
            var validator = new ResetPasswordCommandValidator();
            var command = new ResetPasswordCommand
            {
                Email = "test@email.com",
                Password = "StrongPass123!!",
                Token = "valid-token"
            };

            var result = validator.TestValidate(command);

            result.ShouldNotHaveAnyValidationErrors();
        }

        // ----------------------------
        // Handler Tests
        // ----------------------------
        [Test]
        public async Task Handle_Should_Call_ResetPasswordAsync_And_Return_Success()
        {
            // Arrange
            var command = new ResetPasswordCommand
            {
                Email = "test@email.com",
                Password = "StrongPass123!!",
                Token = "valid-token"
            };

            var expectedResponse = ResultResponse<ResetPasswordResponseDto>.Ok(
                new ResetPasswordResponseDto
                {
                    Code = "200",
                    Token = "new-token"
                });

            _secmanApiClientMock
                .Setup(c => c.ResetPasswordAsync(It.IsAny<ResetPasswordCommand>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual("200", result.Data.Code);
            Assert.AreEqual("new-token", result.Data.Token);

            _secmanApiClientMock.Verify(c => c.ResetPasswordAsync(command), Times.Once);
        }

        [Test]
        public async Task Handle_Should_Return_Failure_When_Api_Returns_Error()
        {
            // Arrange
            var command = new ResetPasswordCommand
            {
                Email = "test@email.com",
                Password = "StrongPass123!!",
                Token = "valid-token"
            };

            var expectedResponse = ResultResponse<ResetPasswordResponseDto>.Failure();

            _secmanApiClientMock
                .Setup(c => c.ResetPasswordAsync(It.IsAny<ResetPasswordCommand>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.IsNull(result.Data);

            _secmanApiClientMock.Verify(c => c.ResetPasswordAsync(command), Times.Once);
        }
    }
}
