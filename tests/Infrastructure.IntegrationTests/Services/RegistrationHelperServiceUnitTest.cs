using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Common.Enums;
using PNet.Framework.Aplication.Common.Wrappers;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Common.Enums;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Security.Commands.CreateUser;
using PNetAuthCoreService.Application.Security.Dto;
using PNetAuthCoreService.Application.Users.Commands.CreateUser;
using PNetAuthCoreService.Application.Users.Dto.Request;
using PNetAuthCoreService.Application.Users.Dto.Response;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Infrastructure.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Linq.Expressions;


namespace PNetAuthCoreService.Tests.Infrastructure.Services
{
    [TestFixture]
    public class RegistrationHelperServiceTests
    {
        private Mock<IUserRepository> _mockUserRepository;
        private Mock<IPNetSystemRepository> _mockNetSystemRepository;
        private Mock<IPerfilRepository> _mockPerfilRepository;
        private Mock<IUserPNetSystemRepository> _mockUserPNetSystemRepository;
        private Mock<IUserPNetSystemProfileRepository> _mockUserPNetSystemProfileRepository;
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private Mock<ILogger<RegistrationService>> _mockLogger;
        private Mock<ISecmanApiClient> _mockSecmanApiClient;
        private RegistrationHelperService _registrationHelperService;

        [SetUp]
        public void Setup()
        {
            _mockUserRepository = new Mock<IUserRepository>();
            _mockNetSystemRepository = new Mock<IPNetSystemRepository>();
            _mockPerfilRepository = new Mock<IPerfilRepository>();
            _mockUserPNetSystemRepository = new Mock<IUserPNetSystemRepository>();
            _mockUserPNetSystemProfileRepository = new Mock<IUserPNetSystemProfileRepository>();
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockLogger = new Mock<ILogger<RegistrationService>>();
            _mockSecmanApiClient = new Mock<ISecmanApiClient>();

            _registrationHelperService = new RegistrationHelperService(
                _mockUserRepository.Object,
                _mockUnitOfWork.Object,
                _mockSecmanApiClient.Object,
                _mockLogger.Object,
                _mockNetSystemRepository.Object,
                _mockPerfilRepository.Object,
                _mockUserPNetSystemRepository.Object,
                _mockUserPNetSystemProfileRepository.Object
            );
        }

        [Test]
        public void UserCreate_WithInternalUser_ReturnsUserWithCorrectProperties()
        {
            // Arrange
            var userData = new InternalUserDto
            {
                Email = "test@example.com"
                
            };

            // Act
            var result = _registrationHelperService.UserCreate(userData);

            // Assert
            Assert.AreEqual("test", result.UserName);
            Assert.AreEqual("test@example.com", result.Email);
            Assert.AreEqual("test", result.FullName);
            Assert.IsTrue(result.IsInternal);
            Assert.AreEqual(Int32.Parse(SecmanUserStates.Active), result.UserStatesId);
            Assert.IsFalse(result.IsRoot);
            Assert.IsFalse(result.IsDeleted);
        }

        [Test]
        public void UserCreate_WithExternalUser_ReturnsUserWithCorrectProperties()
        {
            // Arrange
            var userData = new ExternalUserDto
            {
                Email = "test@example.com",
                Name = "John",
                LastName = "Doe"
               
            };

            // Act
            var result = _registrationHelperService.UserCreate(userData);

            // Assert
            Assert.AreEqual("test", result.UserName);
            Assert.AreEqual("test@example.com", result.Email);
            Assert.AreEqual("John Doe", result.FullName);
            Assert.IsFalse(result.IsInternal);
            Assert.AreEqual(Int32.Parse(SecmanUserStates.Active), result.UserStatesId);
            Assert.IsFalse(result.IsRoot);
            Assert.IsFalse(result.IsDeleted);
        }

        [Test]
        public void UserCreateFromExternal_ReturnsUser()
        {
            // Arrange
            var command = new CreateExternalUserCommand(new ExternalUserDto
            {
                Email = "test@example.com",
                Name = "John",
                LastName = "Doe"
            });

            // Act
            var result = _registrationHelperService.UserCreateFromExternal(command);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("test", result.UserName);
            Assert.AreEqual("test@example.com", result.Email);
        }

        [Test]
        public void UserCreateFromInternal_ReturnsUser()
        {
            // Arrange
            var command = new CreateInternalUserCommand(new InternalUserDto
            {
                Email = "test@example.com"
            });

            // Act
            var result = _registrationHelperService.UserCreateFromInternal(command);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("test", result.UserName);
            Assert.AreEqual("test@example.com", result.Email);
        }

        [Test]
        public async Task CreateUserPNetSystemProfile_ValidData_CreatesRelationships()
        {
            // Arrange
            var user = new User { Id = 1 };
            var userData = new InternalUserDto
            {
                SystemCode = "SYS001",
                ProfileCode = "PROF001"
            };

            var system = new PNetSystem { Id = 10, SystemCode = "SYS001" };
            var profile = new Perfil { Id = 20, ProfileCode = "PROF001" };

            //_mockNetSystemRepository.Setup(x => x.GetOneAsync(It.IsAny<Func<PNetSystem, bool>>()))
            //    .ReturnsAsync(system);
            _mockNetSystemRepository.Setup(x => x.GetOneAsync(It.IsAny<Expression<Func<PNetSystem, bool>>>()))
    .ReturnsAsync(system);

            //_mockPerfilRepository.Setup(x => x.GetOneAsync(It.IsAny<Func<Perfil, bool>>()))
            //    .ReturnsAsync(profile);
            _mockPerfilRepository.Setup(x => x.GetOneAsync(It.IsAny<Expression<Func<Perfil, bool>>>()))
    .ReturnsAsync(profile);

            _mockUserPNetSystemRepository.Setup(x => x.AddAsync(It.IsAny<UserPNetSystem>()))
                .Returns(Task.CompletedTask);

            _mockUserPNetSystemProfileRepository.Setup(x => x.AddAsync(It.IsAny<UserPNetSystemProfile>()))
                .Returns(Task.CompletedTask);

            _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                .Returns(Task.FromResult(1));

            // Act
            await _registrationHelperService.CreateUserPNetSystemProfile(user, userData);

            // Assert
            _mockUserPNetSystemRepository.Verify(x => x.AddAsync(It.Is<UserPNetSystem>(s =>
                s.UserId == user.Id && s.PNetSystemId == system.Id
            )), Times.Once);

            _mockUserPNetSystemProfileRepository.Verify(x => x.AddAsync(It.Is<UserPNetSystemProfile>(p =>
                p.ProfileId == profile.Id
            )), Times.Once);

            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Exactly(2));
        }

        [Test]
        public void CreateSecmanExtUserCommand_ReturnsCommandWithCorrectProperties()
        {
            // Arrange
            var command = new CreateExternalUserCommand(new ExternalUserDto
            {
                Email = "test@example.com",
                Name = "John",
                LastName = "Doe"
                
            });

            var passwordResult = ResultResponse<GeneratePasswordDto>.Ok(new GeneratePasswordDto { Password = "Secure#123" });
            var rolesResult = ResultResponse<SecmanRolesData>.Ok(new SecmanRolesData
            {
                Roles = new List<SecmanRol> { new SecmanRol { Id = 1, Name = "User" } }
            });

            _mockSecmanApiClient.Setup(x => x.GeneratePasswordAsync())
                .ReturnsAsync(passwordResult);

            _mockSecmanApiClient.Setup(x => x.GetSecmanRoles())
                .ReturnsAsync(rolesResult);

            // Act
            var result = _registrationHelperService.CreateSecmanExtUserCommand(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("test@example.com", result.email);
            Assert.AreEqual("John Doe", result.fullname);
            Assert.AreEqual("Secure#123", result.password);
            Assert.AreEqual(Int32.Parse(SecmanUserStates.Active), result.status_id);
            Assert.AreEqual(1, result.organization_id);
            Assert.AreEqual("Usuario externo creado automáticamente", result.comment);
            Assert.AreEqual(0, result.sendPasswordByEmail);
            Assert.IsFalse(result.is_internal);
            Assert.IsNotNull(result.roles);
            Assert.AreEqual(1, result.roles.Count);
        }

        [Test]
        public void CreateSecmanIntUserCommand_ReturnsCommandWithCorrectProperties()
        {
            // Arrange
            var command = new CreateInternalUserCommand(new InternalUserDto
            {
                Email = "test@example.com"
                
            });

            var passwordResult = ResultResponse<GeneratePasswordDto>.Ok(new GeneratePasswordDto { Password = "Secure#123" });
            var rolesResult = ResultResponse<SecmanRolesData>.Ok(new SecmanRolesData
            {
                Roles = new List<SecmanRol> { new SecmanRol { Id = 1, Name = "User" } }
            });

            _mockSecmanApiClient.Setup(x => x.GeneratePasswordAsync())
                .ReturnsAsync(passwordResult);

            _mockSecmanApiClient.Setup(x => x.GetSecmanRoles())
                .ReturnsAsync(rolesResult);

            // Act
            var result = _registrationHelperService.CreateSecmanIntUserCommand(command, CancellationToken.None);

            // Assert
            Assert.AreEqual("test@example.com", result.email);
            Assert.AreEqual("test", result.fullname);
            Assert.AreEqual("Secure#123", result.password);
            Assert.AreEqual(Int32.Parse(SecmanUserStates.Active), result.status_id);
            Assert.AreEqual(1, result.organization_id);
            Assert.AreEqual("Usuario externo creado automáticamente", result.comment);
            Assert.AreEqual(0, result.sendPasswordByEmail);
            Assert.IsTrue(result.is_internal);
            Assert.IsNotNull(result.roles);
            Assert.AreEqual(1, result.roles.Count);
        }

        [Test]
        public async Task VerifySecmanUserAsync_UserNotFound_ReturnsCreateInBothSystems()
        {
            // Arrange
            var email = "test@example.com";
            var usersResult = ResultResponse<List<SecmanUserDto>>.Ok(new List<SecmanUserDto>());

            _mockSecmanApiClient.Setup(x => x.GetSecmanUsers())
                .ReturnsAsync(usersResult);

            // Act
            var result = await _registrationHelperService.VerifySecmanUserAsync(email);

            // Assert
            Assert.AreEqual(SecmanUserAction.CreateInBothSystems, result.Action);
            Assert.IsNull(result.User);
            Assert.IsNull(result.ErrorMessage);
        }

        [Test]
        public async Task VerifySecmanUserAsync_UserActive_ReturnsCreateInAuthCoreOnly()
        {
            // Arrange
            var email = "test@example.com";
            var user = new SecmanUserDto { email = email, status = SecmanUserStates.Active };
            var usersResult = ResultResponse<List<SecmanUserDto>>.Ok(new List<SecmanUserDto> { user });

            _mockSecmanApiClient.Setup(x => x.GetSecmanUsers())
                .ReturnsAsync(usersResult);

            // Act
            var result = await _registrationHelperService.VerifySecmanUserAsync(email);

            // Assert
            Assert.AreEqual(SecmanUserAction.CreateInAuthCoreOnly, result.Action);
            Assert.IsNotNull(result.User);
            Assert.AreEqual(email, result.User.email);
            Assert.IsNull(result.ErrorMessage);
        }

        [Test]
        public async Task VerifySecmanUserAsync_UserInactive_ReturnsInvalidState()
        {
            // Arrange
            var email = "test@example.com";
            var user = new SecmanUserDto { email = email, status = SecmanUserStates.Inactive };
            var usersResult = ResultResponse<List<SecmanUserDto>>.Ok(new List<SecmanUserDto> { user });

            _mockSecmanApiClient.Setup(x => x.GetSecmanUsers())
                .ReturnsAsync(usersResult);

            // Act
            var result = await _registrationHelperService.VerifySecmanUserAsync(email);

            // Assert
            Assert.AreEqual(SecmanUserAction.InvalidState, result.Action);
            Assert.IsNotNull(result.User);
            Assert.AreEqual(email, result.User.email);
            Assert.IsNotNull(result.ErrorMessage);
        }

        [Test]
        public async Task VerifySecmanUserAsync_ApiCallFails_ReturnsInvalidState()
        {
            // Arrange
            var email = "test@example.com";
            var usersResult = ResultResponse<List<SecmanUserDto>>.Failure(new Error(ErrorCodeResponse.Exception, "API call failed"));

            _mockSecmanApiClient.Setup(x => x.GetSecmanUsers())
                .ReturnsAsync(usersResult);

            // Act
            var result = await _registrationHelperService.VerifySecmanUserAsync(email);

            // Assert
            Assert.AreEqual(SecmanUserAction.InvalidState, result.Action);
            Assert.IsNull(result.User);
            Assert.IsNotNull(result.ErrorMessage);
        }

        [Test]
        public async Task VerifySecmanUserAsync_ExceptionThrown_ReturnsInvalidState()
        {
            // Arrange
            var email = "test@example.com";

            _mockSecmanApiClient.Setup(x => x.GetSecmanUsers())
                .ThrowsAsync(new Exception("Unexpected error"));

            // Act
            var result = await _registrationHelperService.VerifySecmanUserAsync(email);

            // Assert
            Assert.AreEqual(SecmanUserAction.InvalidState, result.Action);
            Assert.IsNull(result.User);
            Assert.IsNotNull(result.ErrorMessage);
        }

        [Test]
        public async Task CreateUserPNetSystemProfileFromExternal_CallsCreateUserPNetSystemProfile()
        {
            // Arrange
            var user = new User { Id = 1 };
            var command = new CreateExternalUserCommand(new ExternalUserDto
            {
                SystemCode = "SYS001",
                ProfileCode = "PROF001"
            });

            var system = new PNetSystem { Id = 10, SystemCode = "SYS001" };
            var profile = new Perfil { Id = 20, ProfileCode = "PROF001" };

            
            _mockNetSystemRepository.Setup(x => x.GetOneAsync(It.IsAny<Expression<Func<PNetSystem, bool>>>()))
    .ReturnsAsync(system);

            
            _mockPerfilRepository.Setup(x => x.GetOneAsync(It.IsAny<Expression<Func<Perfil, bool>>>()))
    .ReturnsAsync(profile);

            _mockUserPNetSystemRepository.Setup(x => x.AddAsync(It.IsAny<UserPNetSystem>()))
                .Returns(Task.CompletedTask);

            _mockUserPNetSystemProfileRepository.Setup(x => x.AddAsync(It.IsAny<UserPNetSystemProfile>()))
                .Returns(Task.CompletedTask);

            _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                .Returns(Task.FromResult(1));

            // Act
            await _registrationHelperService.CreateUserPNetSystemProfileFromExternal(user, command);

            // Assert
            _mockUserPNetSystemRepository.Verify(x => x.AddAsync(It.IsAny<UserPNetSystem>()), Times.Once);
            _mockUserPNetSystemProfileRepository.Verify(x => x.AddAsync(It.IsAny<UserPNetSystemProfile>()), Times.Once);
        }

        [Test]
        public async Task CreateUserPNetSystemProfileFromInternal_CallsCreateUserPNetSystemProfile()
        {
            // Arrange
            var user = new User { Id = 1 };
            var command = new CreateInternalUserCommand(new InternalUserDto
            {
                SystemCode = "SYS001",
                ProfileCode = "PROF001"
            });

            var system = new PNetSystem { Id = 10, SystemCode = "SYS001" };
            var profile = new Perfil { Id = 20, ProfileCode = "PROF001" };

            //_mockNetSystemRepository.Setup(x => x.GetOneAsync(It.IsAny<Func<PNetSystem, bool>>()))
            //    .ReturnsAsync(system);
            _mockNetSystemRepository.Setup(x => x.GetOneAsync(It.IsAny<Expression<Func<PNetSystem, bool>>>()))
    .ReturnsAsync(system);

            //_mockPerfilRepository.Setup(x => x.GetOneAsync(It.IsAny<Func<Perfil, bool>>()))
            //    .ReturnsAsync(profile);
            _mockPerfilRepository.Setup(x => x.GetOneAsync(It.IsAny<Expression<Func<Perfil, bool>>>()))
    .ReturnsAsync(profile);

            _mockUserPNetSystemRepository.Setup(x => x.AddAsync(It.IsAny<UserPNetSystem>()))
                .Returns(Task.CompletedTask);

            _mockUserPNetSystemProfileRepository.Setup(x => x.AddAsync(It.IsAny<UserPNetSystemProfile>()))
                .Returns(Task.CompletedTask);

            _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                .Returns(Task.FromResult(1));

            // Act
            await _registrationHelperService.CreateUserPNetSystemProfileFromInternal(user, command);

            // Assert
            _mockUserPNetSystemRepository.Verify(x => x.AddAsync(It.IsAny<UserPNetSystem>()), Times.Once);
            _mockUserPNetSystemProfileRepository.Verify(x => x.AddAsync(It.IsAny<UserPNetSystemProfile>()), Times.Once);
        }
    }
}