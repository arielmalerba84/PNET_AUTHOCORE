using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Commands.UpdateUser;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Users.Commands
{
    [TestFixture]
    public class UpdateUserCommandValidatorUnitTest
    {
        private UpdateUserCommandValidator _validator;
        private Mock<IUserRepository> _mockUserRepository;

        [SetUp]
        public void Setup()
        {
            _mockUserRepository = new Mock<IUserRepository>();
            _validator = new UpdateUserCommandValidator(_mockUserRepository.Object);
        }

        [Test]
        public async Task Validate_WithValidCommand_ShouldNotHaveValidationErrors()
        {
            // Arrange
            var validCommand = new UpdateUserCommand
            {
                Email = "valid@email.com",
                IsEnabled = true,
                IsDeleted = false
            };

            _mockUserRepository.Setup(x => x.GetOneAsync(It.IsAny<Expression<Func<User, bool>>>()))
        .ReturnsAsync(default(User));

            // Act
            var result = await _validator.TestValidateAsync(validCommand);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Test]
        public async Task Validate_WhenEmailIsEmpty_ShouldHaveValidationError()
        {
            // Arrange
            var invalidCommand = new UpdateUserCommand
            {
                Email = "", // Email vacío
                IsEnabled = true,
                IsDeleted = false
            };

            // Act
            var result = await _validator.TestValidateAsync(invalidCommand);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Email)
                  .WithErrorMessage("El Email es obligatorio");
        }

        [Test]
        public async Task Validate_WhenEmailExists_ShouldHaveValidationError()
        {
            // Arrange
            var invalidCommand = new UpdateUserCommand
            {
                Email = "existing@email.com",
                IsEnabled = true,
                IsDeleted = false
            };

            _mockUserRepository.Setup(x => x.GetOneAsync(It.Is<Expression<Func<User, bool>>>(e =>
                e.Compile()(new User { Email = "existing@email.com" }))))
                .ReturnsAsync(new User()); // Return an actual user to simulate existing email

            // Act
            var result = await _validator.TestValidateAsync(invalidCommand);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Email)
                  .WithErrorMessage("Ya existe un Usuario con ese Email.");
        }

        [Test]
        public async Task Validate_WhenEmailExceedsMaxLength_ShouldHaveValidationError()
        {
            // Arrange
            var invalidCommand = new UpdateUserCommand
            {
                Email = new string('a', 151), // 151 caracteres
                IsEnabled = true,
                IsDeleted = false
            };

            // Act
            var result = await _validator.TestValidateAsync(invalidCommand);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Email)
                  .WithErrorMessage("El Email no debe tener mas de 150 caracteres");
        }

      

       
    }
}
