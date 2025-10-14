using FluentAssertions;
using FluentValidation.TestHelper;
using Moq;
using NUnit.Framework;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Users.Commands.CreateUser;
using PNetAuthCoreService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace PNetauthCoreService.Application.UnitTests.Users.Commands
{
    [TestFixture]
    public class CreateUserCommandValidatorUnitTest
    {
        private Mock<IUserRepository> _userRepositoryMock;
        private CreateUserCommandValidator _validator;

        [SetUp]
        public void Setup()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _validator = new CreateUserCommandValidator(_userRepositoryMock.Object);
        }

        [Test]
        public async Task Validate_ValidCommand_ShouldPassValidation()
        {
            // Arrange
            var command = new CreateUserCommand
            {
                UserName = "newuser",
                Email = "newuser@example.com",
                FullName = "New User"
            };

            _userRepositoryMock.Setup(x => x.GetExistingAsync(It.IsAny<bool>()))
                .ReturnsAsync(new List<User>());


            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.IsValid.Should().BeTrue();
        }

        [Test]
        public async Task Validate_EmptyUserName_ShouldFailValidation()
        {
            // Arrange
            var command = new CreateUserCommand
            {
                UserName = "",  // Invalid
                Email = "valid@example.com",
                FullName = "Valid Name"
            };

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.ErrorMessage == "El nombre es obligatorio.");
        }

        [Test]
        public async Task Validate_DuplicateUserName_ShouldFailValidation()
        {
            // Arrange
            var command = new CreateUserCommand
            {
                UserName = "existinguser",
                Email = "valid@example.com",
                FullName = "Valid Name"
            };

            _userRepositoryMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<User, bool>>>()))
              .ReturnsAsync(new User { UserName = "Existing System" });

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.ErrorMessage == "Ya existe un Usuario con ese nombre.");
        }

        [Test]
        public async Task Validate_InvalidEmail_ShouldFailValidation()
        {
            // Arrange
            var command = new CreateUserCommand
            {
                UserName = "validuser",
                Email = "",  // Invalid
                FullName = "Valid Name"
            };

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.ErrorMessage == "El Email es obligatorio.");
        }

        [Test]
        public async Task Validate_DuplicateEmail_ShouldFailValidation()
        {
            // Arrange
            var command = new CreateUserCommand
            {
                UserName = "newuser",
                Email = "existing@example.com",
                FullName = "Valid Name"
            };

            _userRepositoryMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<User, bool>>>()))
              .ReturnsAsync(new User { Email = "Existing Email" });


            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.ErrorMessage == "Ya existe un Usuario con ese Email.");
        }

        [Test]
        public async Task Validate_EmptyFullName_ShouldFailValidation()
        {
            // Arrange
            var command = new CreateUserCommand
            {
                UserName = "validuser",
                Email = "valid@example.com",
                FullName = ""  // Invalid
            };

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.ErrorMessage == "El FullName es obligatorio.");
        }

    }
}
