using FluentAssertions;
using FluentValidation.TestHelper;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Users.Commands.CreateUser;
using PNetAuthCoreService.Application.Users.Dto.Request;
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
    public class CreateInternalUserCommandValidatorUnitTest
    {
        private Mock<IUserRepository> _userRepositoryMock;
        private Mock<IPNetSystemRepository> _netSystemRepositoryMock;
        private Mock<IPerfilRepository> _perfilRepositoryMock;
        private Mock<IUserPNetSystemRepository> _userPNetSystemRepositoryMock;
        private Mock<IUserPNetSystemProfileRepository> _userPNetSystemProfileRepositoryMock;
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<ILogger<CreateInternalUserCommandHandler>> _loggerMock;
        private Mock<ISecmanApiClient> _secmanApiClientMock;
        private Mock<IRegistrationService> _registrationServiceMock;
        private CreateUserIntCommandValidator _validator;

        [SetUp]
        public void Setup()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _netSystemRepositoryMock = new Mock<IPNetSystemRepository>();
            _perfilRepositoryMock = new Mock<IPerfilRepository>();
            _userPNetSystemRepositoryMock = new Mock<IUserPNetSystemRepository>();
            _userPNetSystemProfileRepositoryMock = new Mock<IUserPNetSystemProfileRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _loggerMock = new Mock<ILogger<CreateInternalUserCommandHandler>>();
            _secmanApiClientMock = new Mock<ISecmanApiClient>();
            _registrationServiceMock = new Mock<IRegistrationService>();

            _validator = new CreateUserIntCommandValidator(
                _userRepositoryMock.Object,
                _unitOfWorkMock.Object,
                _secmanApiClientMock.Object,
                _loggerMock.Object,
                _netSystemRepositoryMock.Object,
                _perfilRepositoryMock.Object,
                _userPNetSystemRepositoryMock.Object,
                _userPNetSystemProfileRepositoryMock.Object,
                _registrationServiceMock.Object
            );
        }

        [Test]
        public async Task Validate_ValidCommand_ShouldPassValidation()
        {
            // Arrange
            var request = new InternalUserDto
            {
                Email = "newuser@example.com",
                SystemCode = "SYS001",
                ProfileCode = "PROF001"
            };
            var command = new CreateInternalUserCommand(request);

            // Mock all repository calls to return null (no existing entities)
            _userRepositoryMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<User, bool>>>()))
                .ReturnsAsync((User?)null);
            _netSystemRepositoryMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<PNetSystem, bool>>>()))
                .ReturnsAsync(new PNetSystem { SystemCode = "SYS001", IsDeleted = false });
            _perfilRepositoryMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<Perfil, bool>>>()))
                .ReturnsAsync(new Perfil { ProfileCode = "PROF001", IsDeleted = false });

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.IsValid.Should().BeTrue();
        }

        [Test]
        public async Task Validate_EmptyEmail_ShouldFailValidation()
        {
            // Arrange
            var request = new InternalUserDto
            {
                Email = "",  // Invalid
                SystemCode = "SYS001",
                ProfileCode = "PROF001"
            };
            var command = new CreateInternalUserCommand(request);

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.ErrorMessage == "El email es obligatorio");
        }

        [Test]
        public async Task Validate_InvalidEmailFormat_ShouldFailValidation()
        {
            // Arrange
            var request = new InternalUserDto
            {
                Email = "invalid-email",  // Invalid
                SystemCode = "SYS001",
                ProfileCode = "PROF001"
            };
            var command = new CreateInternalUserCommand(request);

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.ErrorMessage == "El email no tiene formato valido");
        }

        [Test]
        public async Task Validate_DuplicateEmail_ShouldFailValidation()
        {
            // Arrange
            var request = new InternalUserDto
            {
                Email = "existing@example.com",
                SystemCode = "SYS001",
                ProfileCode = "PROF001"
            };
            var command = new CreateInternalUserCommand(request);

            // Mock email exists
            _userRepositoryMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<User, bool>>>()))
                .ReturnsAsync(new User { Email = "existing@example.com" });

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.ErrorMessage == "Ese email ya esta registrado");
        }

        [Test]
        public async Task Validate_EmptySystemCode_ShouldFailValidation()
        {
            // Arrange
            var request = new InternalUserDto
            {
                Email = "test@example.com",
                SystemCode = "",  // Invalid
                ProfileCode = "PROF001"
            };
            var command = new CreateInternalUserCommand(request);

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.ErrorMessage == "El SystemCode es obligatorio");
        }

        [Test]
        public async Task Validate_NonExistingSystemCode_ShouldFailValidation()
        {
            // Arrange
            var request = new InternalUserDto
            {
                Email = "test@example.com",
                SystemCode = "NONEXISTENT",
                ProfileCode = "PROF001"
            };
            var command = new CreateInternalUserCommand(request);

            // Mock system doesn't exist
            _netSystemRepositoryMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<PNetSystem, bool>>>()))
                .ReturnsAsync((PNetSystem?)null);

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.ErrorMessage == "El sistema no existe");
        }

        [Test]
        public async Task Validate_EmptyProfileCode_ShouldFailValidation()
        {
            // Arrange
            var request = new InternalUserDto
            {
                Email = "test@example.com",
                SystemCode = "SYS001",
                ProfileCode = ""  // Invalid
            };
            var command = new CreateInternalUserCommand(request);

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.ErrorMessage == "El ProfileCode es obligatorio");
        }

        [Test]
        public async Task Validate_NonExistingProfileCode_ShouldFailValidation()
        {
            // Arrange
            var request = new InternalUserDto
            {
                Email = "test@example.com",
                SystemCode = "SYS001",
                ProfileCode = "NONEXISTENT"
            };
            var command = new CreateInternalUserCommand(request);

            // Mock profile doesn't exist
            _perfilRepositoryMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<Perfil, bool>>>()))
                .ReturnsAsync((Perfil?)null);

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.ErrorMessage == "El perfil no existe");
        }

        [Test]
        public async Task Validate_DuplicateUsername_ShouldFailValidation()
        {
            // Arrange
            var request = new InternalUserDto
            {
                Email = "existinguser@example.com",  // Username will be "existinguser"
                SystemCode = "SYS001",
                ProfileCode = "PROF001"
            };
            var command = new CreateInternalUserCommand(request);

            // Mock username exists (extracted from email)
            _userRepositoryMock.Setup(r => r.GetOneAsync(It.IsAny<Expression<Func<User, bool>>>()))
                .ReturnsAsync(new User { UserName = "existinguser" });

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.ErrorMessage == "Ese username ya esta registrado");
        }
    }
}
