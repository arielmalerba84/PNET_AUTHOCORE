using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using PNet.Framework.Aplication.Interfaces.Data;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
using PNetAuthCoreService.Application.Users.Commands.CreateUser;
using PNetAuthCoreService.Application.Users.Dto.Request;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Infrastructure.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetauthCoreService.Infrastructure.IntegrationTests.Services
{
    [TestFixture]
    public class RegistrationServiceUnitTest
    {
        private Mock<IUserRepository> _mockUserRepository;
        private Mock<IPNetSystemRepository> _mockNetSystemRepository;
        private Mock<IPerfilRepository> _mockPerfilRepository;
        private Mock<IUserPNetSystemRepository> _mockUserPNetSystemRepository;
        private Mock<IUserPNetSystemProfileRepository> _mockUserPNetSystemProfileRepository;
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private Mock<ILogger<RegistrationService>> _mockLogger;
        private Mock<ISecmanApiClient> _mockSecmanApiClient;
        private Mock<IRegistrationHelperService> _mockHelperService;
        private RegistrationService _registrationService;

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
            _mockHelperService = new Mock<IRegistrationHelperService>();

            _registrationService = new RegistrationService(
                _mockUserRepository.Object,
                _mockUnitOfWork.Object,
                _mockSecmanApiClient.Object,
                _mockLogger.Object,
                _mockNetSystemRepository.Object,
                _mockPerfilRepository.Object,
                _mockUserPNetSystemRepository.Object,
                _mockUserPNetSystemProfileRepository.Object,
                _mockHelperService.Object
            );
        }

        [Test]
        public async Task CreateInternalInAuthCore_ValidCommand_ReturnsSuccessResponse()
        {
            // Arrange
            var command = new CreateInternalUserCommand(new InternalUserDto
            {
                Email = "test@example.com",
                SystemCode = "SYS001",
                ProfileCode = "PROF001"
            });

            var user = new User { Id = 1, Email = "test@example.com" };

            _mockHelperService.Setup(x => x.UserCreateFromInternal(command))
                .Returns(user);

            _mockUserRepository.Setup(x => x.AddAsync(It.IsAny<User>()))
                .Returns(Task.CompletedTask);

            _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                .Returns(Task.FromResult(1));

            _mockHelperService.Setup(x => x.CreateUserPNetSystemProfileFromInternal(It.IsAny<User>(), It.IsAny<CreateInternalUserCommand>()))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _registrationService.CreateInternalInAuthCore(command, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.Data.UserId);
            Assert.AreEqual("Alta exitosa", result.Data.Message);
            Assert.IsTrue(result.Data.Success);

            _mockUserRepository.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Once);
            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
            _mockHelperService.Verify(x => x.CreateUserPNetSystemProfileFromInternal(It.IsAny<User>(), It.IsAny<CreateInternalUserCommand>()), Times.Once);
        }

        [Test]
        public async Task CreateExternalInAuthCore_ValidCommand_ReturnsSuccessResponse()
        {
            // Arrange
            var command = new CreateExternalUserCommand(new ExternalUserDto
            {
                Email = "test@example.com",
                SystemCode = "SYS001",
                ProfileCode = "PROF001",
                Name = "Test",
                LastName = "User"
            });

            var user = new User { Id = 1, Email = "test@example.com" };

            _mockHelperService.Setup(x => x.UserCreateFromExternal(command))
                .Returns(user);

            _mockUserRepository.Setup(x => x.AddAsync(It.IsAny<User>()))
                .Returns(Task.CompletedTask);

            _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                .Returns(Task.FromResult(1));

            _mockHelperService.Setup(x => x.CreateUserPNetSystemProfileFromExternal(It.IsAny<User>(), It.IsAny<CreateExternalUserCommand>()))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _registrationService.CreateExternalInAuthCore(command, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.Data.UserId);
            Assert.AreEqual("Alta exitosa", result.Data.Message);
            Assert.IsTrue(result.Data.Success);

            _mockUserRepository.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Once);
            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
            _mockHelperService.Verify(x => x.CreateUserPNetSystemProfileFromExternal(It.IsAny<User>(), It.IsAny<CreateExternalUserCommand>()), Times.Once);
        }

        [Test]
        public void CreateInternalInAuthCore_WhenSaveChangesFails_ThrowsException()
        {
            // Arrange
            var command = new CreateInternalUserCommand(new InternalUserDto
            {
                Email = "test@example.com",
                SystemCode = "SYS001",
                ProfileCode = "PROF001"
            });

            var user = new User { Id = 1, Email = "test@example.com" };

            _mockHelperService.Setup(x => x.UserCreateFromInternal(command))
                .Returns(user);

            _mockUserRepository.Setup(x => x.AddAsync(It.IsAny<User>()))
                .Returns(Task.CompletedTask);

            _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                .ThrowsAsync(new Exception("Database error"));

            // Act & Assert
            //        await Assert.ThrowsAsync<Exception>(async () =>
            //await _registrationService.CreateInternalInAuthCore(command, CancellationToken.None));

            var exception = Assert.ThrowsAsync<Exception>(async () =>
       await _registrationService.CreateInternalInAuthCore(command, CancellationToken.None));

            Assert.AreEqual("Database error", exception.Message);

            _mockUserRepository.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Once);
            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
            _mockHelperService.Verify(x => x.CreateUserPNetSystemProfileFromInternal(It.IsAny<User>(), It.IsAny<CreateInternalUserCommand>()), Times.Never);
        }

        [Test]
        public void CreateExternalInAuthCore_WhenSaveChangesFails_ThrowsException()
        {
            // Arrange
            var command = new CreateExternalUserCommand(new ExternalUserDto
            {
                Email = "test@example.com",
                SystemCode = "SYS001",
                ProfileCode = "PROF001",
                Name = "Test",
                LastName = "User"
            });

            var user = new User { Id = 1, Email = "test@example.com" };

            _mockHelperService.Setup(x => x.UserCreateFromExternal(command))
                .Returns(user);

            _mockUserRepository.Setup(x => x.AddAsync(It.IsAny<User>()))
                .Returns(Task.CompletedTask);

            _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                .ThrowsAsync(new Exception("Database error"));

            // Act & Assert
            var exception = Assert.ThrowsAsync<Exception>(async () =>
                await _registrationService.CreateExternalInAuthCore(command, CancellationToken.None));

            Assert.AreEqual("Database error", exception.Message);

            _mockUserRepository.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Once);
            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
            _mockHelperService.Verify(x => x.CreateUserPNetSystemProfileFromExternal(It.IsAny<User>(), It.IsAny<CreateExternalUserCommand>()), Times.Never);
        }

        [Test]
        public async Task CreateInternalInAuthCore_VerifyUserProperties()
        {
            // Arrange
            var command = new CreateInternalUserCommand(new InternalUserDto
            {
                Email = "test@example.com",
                SystemCode = "SYS001",
                ProfileCode = "PROF001"
            });

            var expectedUser = new User
            {
                Id = 1,
                Email = "test@example.com",
                UserName = "test",
                FullName = "Test User"
            };

            _mockHelperService.Setup(x => x.UserCreateFromInternal(command))
                .Returns(expectedUser);

            _mockUserRepository.Setup(x => x.AddAsync(It.IsAny<User>()))
                .Callback<User>(user =>
                {
                    Assert.AreEqual(expectedUser.Email, user.Email);
                    Assert.AreEqual(expectedUser.UserName, user.UserName);
                    Assert.AreEqual(expectedUser.FullName, user.FullName);
                })
                .Returns(Task.CompletedTask);

            _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                .Returns(Task.FromResult(1));

            _mockHelperService.Setup(x => x.CreateUserPNetSystemProfileFromInternal(It.IsAny<User>(), It.IsAny<CreateInternalUserCommand>()))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _registrationService.CreateInternalInAuthCore(command, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.Data.UserId);

            _mockUserRepository.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Once);
            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        [Test]
        public async Task CreateExternalInAuthCore_VerifyUserProperties()
        {
            // Arrange
            var command = new CreateExternalUserCommand(new ExternalUserDto
            {
                Email = "test@example.com",
                SystemCode = "SYS001",
                ProfileCode = "PROF001",
                Name = "Test",
                LastName = "User"
            });

            var expectedUser = new User
            {
                Id = 1,
                Email = "test@example.com",
                UserName = "test",
                FullName = "Test User"
            };

            _mockHelperService.Setup(x => x.UserCreateFromExternal(command))
                .Returns(expectedUser);

            _mockUserRepository.Setup(x => x.AddAsync(It.IsAny<User>()))
                .Callback<User>(user =>
                {
                    Assert.AreEqual(expectedUser.Email, user.Email);
                    Assert.AreEqual(expectedUser.UserName, user.UserName);
                    Assert.AreEqual(expectedUser.FullName, user.FullName);
                })
                .Returns(Task.CompletedTask);

            _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
                .Returns(Task.FromResult(1));

            _mockHelperService.Setup(x => x.CreateUserPNetSystemProfileFromExternal(It.IsAny<User>(), It.IsAny<CreateExternalUserCommand>()))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _registrationService.CreateExternalInAuthCore(command, CancellationToken.None);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, result.Data.UserId);

            _mockUserRepository.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Once);
            _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
        }
    }
}
