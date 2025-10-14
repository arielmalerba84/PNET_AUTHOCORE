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
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Application.UnitTests.Users.Commands
{
    [TestFixture]
    public class CreateExternalUserCommandValidatorUnitTest
    {
        private Mock<IUserRepository> _mockUserRepository;
        private Mock<IPNetSystemRepository> _mockNetSystemRepository;
        private Mock<IPerfilRepository> _mockPerfilRepository;
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private Mock<ISecmanApiClient> _mockSecmanApiClient;
        private Mock<ILogger<CreateExternalUserCommandHandler>> _mockLogger;
        private Mock<IRegistrationService> _mockRegistrationService;
        private CreateUserExtCommandValidator _validator;

        [SetUp]
        public void Setup()
        {
            _mockUserRepository = new Mock<IUserRepository>();
            _mockNetSystemRepository = new Mock<IPNetSystemRepository>();
            _mockPerfilRepository = new Mock<IPerfilRepository>();
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockSecmanApiClient = new Mock<ISecmanApiClient>();
            _mockLogger = new Mock<ILogger<CreateExternalUserCommandHandler>>();
            _mockRegistrationService = new Mock<IRegistrationService>();

            _validator = new CreateUserExtCommandValidator(
                _mockUserRepository.Object,
                _mockUnitOfWork.Object,
                _mockSecmanApiClient.Object,
                _mockLogger.Object,
                _mockNetSystemRepository.Object,
                _mockPerfilRepository.Object,
                It.IsAny<IUserPNetSystemRepository>(),
                It.IsAny<IUserPNetSystemProfileRepository>(),
                _mockRegistrationService.Object
            );
        }

        [Test]
        public async Task Validate_ValidCommand_ShouldPassValidation()
        {
            // Arrange
            var command = new CreateExternalUserCommand(new ExternalUserDto
            {
                Email = "test@example.com",
                SystemCode = "TEST_SYSTEM",
                ProfileCode = "TEST_PROFILE"
            });

            _mockUserRepository.Setup(x => x.GetOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<User, bool>>>()))
                .ReturnsAsync((User?)null);

            _mockNetSystemRepository.Setup(x => x.GetOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<PNetSystem, bool>>>()))
                .ReturnsAsync(new PNetSystem { SystemCode = "TEST_SYSTEM", IsDeleted = false });

            _mockPerfilRepository.Setup(x => x.GetOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Perfil, bool>>>()))
                .ReturnsAsync(new Perfil { ProfileCode = "TEST_PROFILE", IsDeleted = false });

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.IsValid.Should().BeTrue();
        }

        [Test]
        public async Task Validate_ExistingEmail_ShouldFailValidation()
        {
            // Arrange
            var command = new CreateExternalUserCommand(new ExternalUserDto
            {
                Email = "existing@example.com",
                SystemCode = "TEST_SYSTEM",
                ProfileCode = "TEST_PROFILE"
            });

            _mockUserRepository.Setup(x => x.GetOneAsync(It.Is<System.Linq.Expressions.Expression<Func<User, bool>>>(expr =>
                expr.Compile().Invoke(new User { Email = "existing@example.com" }))))
                .ReturnsAsync(new User { Email = "existing@example.com" });

            _mockNetSystemRepository.Setup(x => x.GetOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<PNetSystem, bool>>>()))
                .ReturnsAsync(new PNetSystem { SystemCode = "TEST_SYSTEM", IsDeleted = false });

            _mockPerfilRepository.Setup(x => x.GetOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Perfil, bool>>>()))
                .ReturnsAsync(new Perfil { ProfileCode = "TEST_PROFILE", IsDeleted = false });

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.ShouldHaveValidationErrorFor(x => x.Request.Email)
                .WithErrorMessage("Ese email ya esta registrado");
        }

        [Test]
        public async Task Validate_NonExistingSystem_ShouldFailValidation()
        {
            // Arrange
            var command = new CreateExternalUserCommand(new ExternalUserDto
            {
                Email = "test@example.com",
                SystemCode = "NON_EXISTING_SYSTEM",
                ProfileCode = "TEST_PROFILE"
            });

            _mockUserRepository.Setup(x => x.GetOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<User, bool>>>()))
                .ReturnsAsync((User?)null);

            _mockNetSystemRepository.Setup(x => x.GetOneAsync(It.Is<System.Linq.Expressions.Expression<Func<PNetSystem, bool>>>(expr =>
                expr.Compile().Invoke(new PNetSystem { SystemCode = "NON_EXISTING_SYSTEM", IsDeleted = false }))))
                .ReturnsAsync((PNetSystem?)null);

            _mockPerfilRepository.Setup(x => x.GetOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Perfil, bool>>>()))
                .ReturnsAsync(new Perfil { ProfileCode = "TEST_PROFILE", IsDeleted = false });

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.ShouldHaveValidationErrorFor(x => x.Request.SystemCode)
                .WithErrorMessage("El sistema no existe");
        }

        [Test]
        public async Task Validate_NonExistingProfile_ShouldFailValidation()
        {
            // Arrange
            var command = new CreateExternalUserCommand(new ExternalUserDto
            {
                Email = "test@example.com",
                SystemCode = "TEST_SYSTEM",
                ProfileCode = "NON_EXISTING_PROFILE"
            });

            _mockUserRepository.Setup(x => x.GetOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<User, bool>>>()))
                .ReturnsAsync((User?)null);

            _mockNetSystemRepository.Setup(x => x.GetOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<PNetSystem, bool>>>()))
                .ReturnsAsync(new PNetSystem { SystemCode = "TEST_SYSTEM", IsDeleted = false });

            _mockPerfilRepository.Setup(x => x.GetOneAsync(It.Is<System.Linq.Expressions.Expression<Func<Perfil, bool>>>(expr =>
                expr.Compile().Invoke(new Perfil { ProfileCode = "NON_EXISTING_PROFILE", IsDeleted = false }))))
                .ReturnsAsync((Perfil?)null);

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.ShouldHaveValidationErrorFor(x => x.Request.ProfileCode)
                .WithErrorMessage("El perfil no existe");
        }

        [Test]
        public async Task Validate_ExistingUsername_ShouldFailValidation()
        {
            // Arrange
            var command = new CreateExternalUserCommand(new ExternalUserDto
            {
                Email = "existinguser@example.com", // Username will be "existinguser"
                SystemCode = "TEST_SYSTEM",
                ProfileCode = "TEST_PROFILE"
            });

            _mockUserRepository.Setup(x => x.GetOneAsync(It.Is<System.Linq.Expressions.Expression<Func<User, bool>>>(expr =>
                expr.Compile().Invoke(new User { UserName = "existinguser" }))))
                .ReturnsAsync(new User { UserName = "existinguser" });

            _mockNetSystemRepository.Setup(x => x.GetOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<PNetSystem, bool>>>()))
                .ReturnsAsync(new PNetSystem { SystemCode = "TEST_SYSTEM", IsDeleted = false });

            _mockPerfilRepository.Setup(x => x.GetOneAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Perfil, bool>>>()))
                .ReturnsAsync(new Perfil { ProfileCode = "TEST_PROFILE", IsDeleted = false });

            // Act
            var result = await _validator.TestValidateAsync(command);

            // Assert
            result.IsValid.Should().BeFalse();
            result.ShouldHaveValidationErrorFor(x => x)
                .WithErrorMessage("Ese username ya esta registrado");
        }
    }
}
