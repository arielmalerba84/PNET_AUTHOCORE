using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Commands.DeleteUser;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Users.Commands
{
    [TestFixture]
    public class DeleteUserCommandValidatorUnitTest
    {
        private DeleteUserCommandValidator _validator;
        private Mock<IUserRepository> _mockUserRepository;

        [SetUp]
        public void Setup()
        {
            _mockUserRepository = new Mock<IUserRepository>();
            _validator = new DeleteUserCommandValidator(_mockUserRepository.Object);
        }

        [Test]
        public async Task Validate_WithValidCommand_ShouldNotHaveValidationErrors()
        {
            // Arrange
            var command = new DeleteUserCommand { UserId = 1 };
            _mockUserRepository.Setup(x => x.GetByIdAsync(1))
                              .ReturnsAsync(new User { UserId = 1 });

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Test]
        public async Task Validate_WhenUserDoesNotExist_ShouldHaveValidationError()
        {
            // Arrange
            var command = new DeleteUserCommand { UserId = 99 }; // ID inexistente
            _mockUserRepository.Setup(x => x.GetByIdAsync(99)).ReturnsAsync((User)null!);

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.UserId)
                  .WithErrorMessage("No existe Usuario con ese ID");
        }

        [Test]
        public async Task Validate_WhenIdIsZeroOrNegative_ShouldHaveValidationError()
        {
            // Arrange
            var command1 = new DeleteUserCommand { UserId = 0 };
            var command2 = new DeleteUserCommand { UserId = -1 };

            // Act
            var result1 = await _validator.TestValidateAsync(command1);
            var result2 = await _validator.TestValidateAsync(command2);

            // Assert
            result1.ShouldHaveValidationErrorFor(x => x.UserId)
                   .WithErrorMessage("El ID debe ser mayor a cero.");

            result2.ShouldHaveValidationErrorFor(x => x.UserId)
                   .WithErrorMessage("El ID debe ser mayor a cero.");
        }

        [Test]
        public async Task Validate_WhenIdIsEmpty_ShouldHaveValidationError()
        {
            // Arrange
            var command = new DeleteUserCommand { UserId = 0 }; // 0 se considera empty para int

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.UserId)
                  .WithErrorMessage("El campo ID es obligatorio");
        }
    }
}
